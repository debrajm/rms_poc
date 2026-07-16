namespace TaskScheduler.Utilities
{
    public static class Logger
    {
        public static void LogResponse(string message)
        {
            string logDirectory = "Logs";
            string logFileName = $"Log_{DateTime.Now:yyyyMMdd}.txt";
            string logFilePath = Path.Combine(logDirectory, logFileName);

            // Ensure the log directory exists
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            // Append the message to the log file
            using (StreamWriter writer = new StreamWriter(logFilePath, true))
            {
                writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
            }
        }
    }
}
