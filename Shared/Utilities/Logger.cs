using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Utilities
{
    public static class Logger
    {
        private static readonly string logFile =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "app_log.txt");

        public static void Log(string message)
        {
            try
            {
                var logDir = Path.GetDirectoryName(logFile);
                if (!Directory.Exists(logDir))
                {
                    Directory.CreateDirectory(logDir!);
                }

                using var writer = new StreamWriter(logFile, append: true);
                writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}");
            }
            catch
            {
               
            }
        }

        public static void LogError(string message, Exception ex)
        {
            Log($"ERROR: {message} | Exception: {ex.Message}");
        }
    }
}
