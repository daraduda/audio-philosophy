using System;
using log4net;

namespace BizicoSoft.Solution.Web.Logger
{
    public class LogWrapper
    {
        private readonly ILog _log;

        public LogWrapper(ILog log) { _log = log; }

        public void Error(string message) => _log.Error(message);
        public void Error(string message, Exception exception) => _log.Error(message, exception);
        public void Info(string message) => _log.Info(message);
        public void Warn(string message) => _log.Warn(message);
    }

    public static class LoggerManager
    {
        private static readonly ILog _logFile = LogManager.GetLogger("FileLogger");
        private static readonly ILog _logEmail = LogManager.GetLogger("EmailLogger");

        public static LogWrapper LogFile { get; } = new LogWrapper(_logFile);
        public static LogWrapper LogEmail { get; } = new LogWrapper(_logEmail);

        public static void InitLogger() { }
    }
}
