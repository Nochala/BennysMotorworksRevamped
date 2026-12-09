using System;
using System.Collections.Generic;
using System.Text;
using GTA;
using GTA.Native;

namespace BennysMotorworksRevamped
{
    public static partial class Helper
    {
        private const int StoryNeonField = 92;
        private const int StoryPlateField = 27;
        private static StoryVehicleState _storyWorkshopBaseline;

        private static void CaptureStoryVehicleBaseline(Vehicle target)
        {
            if (target.Handle != _storyWorkshopVehicleHandle)
            {
                return;
            }

            try
            {
                _storyWorkshopBaseline = ReadStoryVehicleState(target);
            }
            catch (Exception ex)
            {
                Logger.Debug("Could not read the workshop vehicle's initial upgrades. " + ex.Message);
            }
        }

        private static bool SaveStoryVehicleChanges(Vehicle target, StoryVehicleChanges changes, int stored, int active)
        {
            if (Function.Call<bool>(Hash.NETWORK_IS_GAME_IN_PROGRESS)
                || Game.Player.Character.CurrentVehicle?.Handle != target.Handle)
            {
                throw new InvalidOperationException("The workshop vehicle is no longer the current Story Mode vehicle.");
            }

            var updates = new List<StoryRecordUpdate>(2);
            StageStoryRecordUpdate(updates, stored, target.Model.Hash, changes);
            if (active >= 0 && active != stored)
            {
                StageStoryRecordUpdate(updates, active, target.Model.Hash, changes);
            }
            if (updates.Count == 0)
            {
                Logger.Debug("The Story Mode vehicle record already has these upgrades.");
                return false;
            }

            try
            {
                foreach (StoryRecordUpdate update in updates)
                {
                    update.Apply();
                }
                foreach (StoryRecordUpdate update in updates)
                {
                    update.Verify();
                }
                return true;
            }
            catch
            {
                for (int i = updates.Count - 1; i >= 0; i--)
                {
                    updates[i].Rollback();
                }
                throw;
            }
        }

        private static void StageStoryRecordUpdate(List<StoryRecordUpdate> updates, int record, int model, StoryVehicleChanges changes)
        {
            var update = new StoryRecordUpdate(record, model, _storyWorkshopEntryPlate, changes);
            if (update.HasFields)
            {
                updates.Add(update);
            }
        }

        private sealed class StoryVehicleState
        {
            public readonly Dictionary<int, int> Fields;
            public readonly string Plate;

            public StoryVehicleState(Dictionary<int, int> fields, string plate)
            {
                Fields = fields;
                Plate = plate;
            }

            public StoryVehicleChanges ChangesTo(StoryVehicleState current)
            {
                var fields = new Dictionary<int, int>();
                foreach (var field in current.Fields)
                {
                    if (field.Key != StoryNeonField && field.Value != Fields[field.Key])
                    {
                        fields.Add(field.Key, field.Value);
                    }
                }

                int neonMask = Fields[StoryNeonField] ^ current.Fields[StoryNeonField];
                return new StoryVehicleChanges(fields, neonMask, current.Fields[StoryNeonField],
                    NormalizeStoryPlate(Plate) == NormalizeStoryPlate(current.Plate) ? null : current.Plate);
            }
        }

        private sealed class StoryVehicleChanges
        {
            public readonly Dictionary<int, int> Fields;
            public readonly int NeonMask;
            public readonly int NeonFlags;
            public readonly string Plate;

            public StoryVehicleChanges(Dictionary<int, int> fields, int neonMask, int neonFlags, string plate)
            {
                Fields = fields;
                NeonMask = neonMask;
                NeonFlags = neonFlags;
                Plate = plate;
            }

            public bool IsEmpty => Fields.Count == 0 && NeonMask == 0 && Plate == null;
        }

        private sealed class StoryRecordUpdate
        {
            private readonly int _record;
            private readonly int _model;
            private readonly long _originalPlateFirst;
            private readonly long _originalPlateSecond;
            private readonly long _updatedPlateFirst;
            private readonly long _updatedPlateSecond;
            private readonly List<StoryRecordField> _fields = new List<StoryRecordField>();
            private int _writesStarted;

            public StoryRecordUpdate(int record, int model, string entryPlate, StoryVehicleChanges changes)
            {
                _record = record;
                _model = model;
                _originalPlateFirst = ReadSlot(record + StoryPlateField);
                _originalPlateSecond = ReadSlot(record + StoryPlateField + 1);
                if (!MatchesStoryVehicleRecord(record, model) || ReadOriginalPlate() != entryPlate)
                {
                    throw new InvalidOperationException("The Story Mode vehicle record changed before saving.");
                }

                _updatedPlateFirst = _originalPlateFirst;
                _updatedPlateSecond = _originalPlateSecond;

                foreach (var field in changes.Fields)
                {
                    AddIntegerField(field.Key, field.Value, -1);
                }
                if (changes.NeonMask != 0)
                {
                    AddIntegerField(StoryNeonField, changes.NeonFlags, changes.NeonMask);
                }
                if (changes.Plate != null)
                {
                    byte[] text = Encoding.UTF8.GetBytes(changes.Plate);
                    byte[] plate = new byte[16];
                    if (text.Length >= plate.Length)
                    {
                        throw new InvalidOperationException("The vehicle plate exceeds the Story Mode record size.");
                    }

                    text.CopyTo(plate, 0);
                    _updatedPlateFirst = BitConverter.ToInt64(plate, 0);
                    _updatedPlateSecond = BitConverter.ToInt64(plate, 8);
                    AddField(StoryPlateField, _originalPlateFirst, _updatedPlateFirst);
                    AddField(StoryPlateField + 1, _originalPlateSecond, _updatedPlateSecond);
                }
            }

            public bool HasFields => _fields.Count != 0;

            private string ReadOriginalPlate()
            {
                byte[] bytes = new byte[16];
                BitConverter.GetBytes(_originalPlateFirst).CopyTo(bytes, 0);
                BitConverter.GetBytes(_originalPlateSecond).CopyTo(bytes, 8);
                int length = Array.IndexOf(bytes, (byte)0);
                return NormalizeStoryPlate(Encoding.ASCII.GetString(bytes, 0, length < 0 ? bytes.Length : length));
            }

            private void AddIntegerField(int field, int value, int mask)
            {
                long original = ReadSlot(_record + field);
                long updated = (original & ~(long)(uint)mask) | ((long)(uint)(value & mask));
                AddField(field, original, updated);
            }

            private void AddField(int field, long original, long updated)
            {
                if (original != updated)
                {
                    _fields.Add(new StoryRecordField(_record + field, original, updated));
                }
            }

            public void Apply()
            {
                if (!MatchesStoryVehicleRecord(_record, _model)
                    || ReadSlot(_record + StoryPlateField) != _originalPlateFirst
                    || ReadSlot(_record + StoryPlateField + 1) != _originalPlateSecond)
                {
                    throw new InvalidOperationException("The Story Mode vehicle record changed before writing.");
                }

                foreach (StoryRecordField field in _fields)
                {
                    if (ReadSlot(field.Index) != field.Original)
                    {
                        throw new InvalidOperationException("A Story Mode vehicle field changed before writing.");
                    }
                    _writesStarted++;
                    GlobalVariable.Get(field.Index).Write(field.Updated);
                }
            }

            public void Verify()
            {
                if (!MatchesStoryVehicleRecord(_record, _model)
                    || ReadSlot(_record + StoryPlateField) != _updatedPlateFirst
                    || ReadSlot(_record + StoryPlateField + 1) != _updatedPlateSecond)
                {
                    throw new InvalidOperationException("Could not verify the saved Story Mode vehicle identity.");
                }

                foreach (StoryRecordField field in _fields)
                {
                    if (ReadSlot(field.Index) != field.Updated)
                    {
                        throw new InvalidOperationException("Could not verify a saved Story Mode vehicle field.");
                    }
                }
            }

            public void Rollback()
            {
                if (_writesStarted == 0)
                {
                    return;
                }

                try
                {
                    long plateFirst = ReadSlot(_record + StoryPlateField);
                    long plateSecond = ReadSlot(_record + StoryPlateField + 1);
                    if (!MatchesStoryVehicleRecord(_record, _model)
                        || (plateFirst != _originalPlateFirst && plateFirst != _updatedPlateFirst)
                        || (plateSecond != _originalPlateSecond && plateSecond != _updatedPlateSecond))
                    {
                        Logger.Debug("Could not roll back the Story Mode vehicle save because the record identity changed.");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Debug("Could not verify the Story Mode vehicle record for rollback. " + ex.Message);
                    return;
                }

                for (int i = _writesStarted - 1; i >= 0; i--)
                {
                    StoryRecordField field = _fields[i];
                    try
                    {
                        if (ReadSlot(field.Index) == field.Updated)
                        {
                            GlobalVariable.Get(field.Index).Write(field.Original);
                            if (ReadSlot(field.Index) != field.Original)
                            {
                                Logger.Debug("Could not verify rollback of Story Mode vehicle field " + field.Index + ".");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Debug("Could not roll back Story Mode vehicle field " + field.Index + ". " + ex.Message);
                    }
                }
            }

            private static long ReadSlot(int index)
            {
                return GlobalVariable.Get(index).Read<long>();
            }
        }

        private readonly struct StoryRecordField
        {
            public readonly int Index;
            public readonly long Original;
            public readonly long Updated;

            public StoryRecordField(int index, long original, long updated)
            {
                Index = index;
                Original = original;
                Updated = updated;
            }
        }
    }
}
