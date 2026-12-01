using System;
using System.IO;

namespace ProjectSpaceStation
{
    public static class Logger
    {
        private static readonly object Sync = new object();

        public static void Log(string message)
        {
            try
            {
                string directory = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "OrbitalCommandConsole");
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, "log.txt");

                lock (Sync)
                    File.AppendAllText(path, DateTime.UtcNow.ToString("O") + " | " + message + Environment.NewLine);
            }
            catch (IOException)
            {
                Console.WriteLine("[WARNING] Log file could not be written.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("[WARNING] Permission denied while writing the log file.");
            }
        }
    }
}