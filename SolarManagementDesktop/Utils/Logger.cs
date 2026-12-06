using System;
using System.IO;

namespace SolarManagement
{
    // Static logger utility for recording runtime exceptions and diagnostics.
    public static class Logger
    {
        private static string GetLogFile()
        {
            return $"log_{DateTime.Now:yyyy-MM-dd}.txt";
        }

        public static void Log(string message)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(GetLogFile(), true))
                {
                    sw.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
                }
            }
            catch
            {
                // Avoid recursive failures if logging itself cannot write to disk.
            }
        }

        public static void Log(Exception ex)
        {
            if (ex == null) return;
            try
            {
                using (StreamWriter sw = new StreamWriter(GetLogFile(), true))
                {
                    sw.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex.Message}");
                    sw.WriteLine(ex.StackTrace);
                    sw.WriteLine(new string('-', 60));
                }
            }
            catch
            {
                // Avoid recursive failures if logging itself cannot write to disk.
            }
        }
    }
}
