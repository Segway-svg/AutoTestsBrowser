namespace Task3.ConfigData.Logger
{
    public static class FileLogger
    {
        private static string _logFilePath = "C:\\Users\\Сергей\\Desktop\\Logs";

        public static void Initialize(string logPath)
        {
            _logFilePath = logPath;
            Directory.CreateDirectory(Path.GetDirectoryName(_logFilePath));
            Log("Logger initialized");
        }

        public static void Log(string message)
        {
            try
            {
                File.AppendAllText(_logFilePath,
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write log: {ex.Message}");
            }
        }

        public static void LogError(string message, Exception ex = null)
        {
            var errorMessage = $"ERROR: {message}";
            if (ex != null)
            {
                errorMessage += $"\nException: {ex}";
            }
            Log(errorMessage);
        }
    }
}
