using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace RevokeMsgPatcher.Utils
{
    /// <summary>
    /// 日志类
    /// </summary>
    public class Logger
    {
        private static readonly Lazy<Logger> _instance = new Lazy<Logger>(() => new Logger());

        /// <summary>
        /// 单例实例
        /// </summary>
        public static Logger Instance => _instance.Value;

        private readonly object _lock = new object();
        private readonly string _logFilePath;

        /// <summary>
        /// 构造函数
        /// </summary>
        private Logger()
        {
            string logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            Directory.CreateDirectory(logDir);
            string logFileName = $"revokemsgpatcher_{DateTime.Now:yyyyMMddHHmmss}.log";
            _logFilePath = Path.Combine(logDir, logFileName);

            // 写入日志头
            WriteLog("日志系统初始化完成", LogLevel.Info);
        }

        /// <summary>
        /// 日志级别
        /// </summary>
        public enum LogLevel
        {
            Debug,
            Info,
            Warn,
            Error,
            Fatal
        }

        /// <summary>
        /// 写入日志
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="level">日志级别</param>
        /// <param name="exception">异常信息</param>
        public void WriteLog(string message, LogLevel level = LogLevel.Info, Exception exception = null)
        {
            lock (_lock)
            {
                try
                {
                    StringBuilder logEntry = new StringBuilder();
                    logEntry.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] {message}");

                    if (exception != null)
                    {
                        logEntry.AppendLine($"Exception: {exception.Message}");
                        logEntry.AppendLine($"Stack Trace: {exception.StackTrace}");
                    }

                    File.AppendAllText(_logFilePath, logEntry.ToString());

                    // 同时输出到控制台
                    if (level >= LogLevel.Info || DebugUtil.IsDebugMode)
                    {
                        Console.ForegroundColor = GetLogColor(level);
                        Console.WriteLine(logEntry.ToString());
                        Console.ResetColor();
                    }
                }
                catch (Exception e)
                {
                    // 确保日志系统本身的异常不会导致程序崩溃
                    Console.WriteLine($"日志写入失败: {e.Message}");
                }
            }
        }

        /// <summary>
        /// 获取日志颜色
        /// </summary>
        /// <param name="level">日志级别</param>
        /// <returns>控制台颜色</returns>
        private ConsoleColor GetLogColor(LogLevel level)
        {
            switch (level)
            {
                case LogLevel.Debug: return ConsoleColor.Gray;
                case LogLevel.Info: return ConsoleColor.White;
                case LogLevel.Warn: return ConsoleColor.Yellow;
                case LogLevel.Error: return ConsoleColor.Red;
                case LogLevel.Fatal: return ConsoleColor.DarkRed;
                default: return ConsoleColor.White;
            }
        }

        /// <summary>
        /// 调试日志
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="exception">异常信息</param>
        public void Debug(string message, Exception exception = null)
        {
            WriteLog(message, LogLevel.Debug, exception);
        }

        /// <summary>
        /// 信息日志
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="exception">异常信息</param>
        public void Info(string message, Exception exception = null)
        {
            WriteLog(message, LogLevel.Info, exception);
        }

        /// <summary>
        /// 警告日志
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="exception">异常信息</param>
        public void Warn(string message, Exception exception = null)
        {
            WriteLog(message, LogLevel.Warn, exception);
        }

        /// <summary>
        /// 错误日志
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="exception">异常信息</param>
        public void Error(string message, Exception exception = null)
        {
            WriteLog(message, LogLevel.Error, exception);
        }

        /// <summary>
        /// 致命日志
        /// </summary>
        /// <param name="message">日志消息</param>
        /// <param name="exception">异常信息</param>
        public void Fatal(string message, Exception exception = null)
        {
            WriteLog(message, LogLevel.Fatal, exception);
        }
    }

    /// <summary>
    /// 调试工具类
    /// </summary>
    public static class DebugUtil
    {
        private static readonly bool _isDebugMode;

        /// <summary>
        /// 是否为调试模式
        /// </summary>
        public static bool IsDebugMode => _isDebugMode;

        /// <summary>
        /// 静态构造函数
        /// </summary>
        static DebugUtil()
        {
#if DEBUG
            _isDebugMode = true;
#else
            _isDebugMode = false;
#endif
        }
    }
}