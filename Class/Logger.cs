using System;
using System.IO;

namespace BennysMotorworksRevamped
{
    public static class Logger
    {
        private static readonly object SyncRoot = new object();
        private static string _sessionLogPath;

        public static bool Enabled => Helper.optLogging;
        public static bool DebugEnabled => Helper.optDebugLogging;

        private static string LogDirectory => AppDomain.CurrentDomain.BaseDirectory;
        private static string LogFilePath => Path.Combine(LogDirectory, "BennysMotorworksRevamped.log");

        public static void Initialize()
        {
            try
            {
                lock (SyncRoot)
                {
                    PrepareSessionFile();
                }
            }
            catch
            {
            }
        }

        public static void Log(object message)
        {
            if (!Enabled)
            {
                return;
            }

            AppendLine(message);
        }

        public static void Debug(object message)
        {
            if (!DebugEnabled)
            {
                return;
            }

            AppendLine("[DEBUG] " + message);
        }

        private static void AppendLine(object message)
        {
            try
            {
                lock (SyncRoot)
                {
                    PrepareSessionFile();
                    string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}: {message}";
                    try
                    {
                        WriteLine(_sessionLogPath, entry);
                    }
                    catch (IOException) when (_sessionLogPath == LogFilePath)
                    {
                        UseAlternateSessionLog();
                        WriteLine(_sessionLogPath, entry);
                    }
                }
            }
            catch
            {
            }
        }

        private static void PrepareSessionFile()
        {
            if (_sessionLogPath != null || (!Enabled && !DebugEnabled))
            {
                return;
            }

            Directory.CreateDirectory(LogDirectory);

            try
            {
                using (OpenLog(LogFilePath, FileMode.Create))
                {
                    _sessionLogPath = LogFilePath;
                }
            }
            catch (IOException)
            {
                UseAlternateSessionLog();
            }
        }

        private static void UseAlternateSessionLog()
        {
            string path = Path.Combine(LogDirectory, $"BennysMotorworksRevamped.{DateTime.Now:yyyyMMdd-HHmmss-fffffff}.log");
            WriteLine(path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}: The main log file is unavailable. This log contains current session entries.");
            _sessionLogPath = path;
        }

        private static void WriteLine(string path, string entry)
        {
            using (var writer = new StreamWriter(OpenLog(path, FileMode.Append)))
            {
                writer.WriteLine(entry);
            }
        }

        private static FileStream OpenLog(string path, FileMode mode)
        {
            return new FileStream(path, mode, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
        }
    }

    public static class logger
    {
        public static void Log(object message) => Logger.Log(message);
        public static void Debug(object message) => Logger.Debug(message);
    }
}
