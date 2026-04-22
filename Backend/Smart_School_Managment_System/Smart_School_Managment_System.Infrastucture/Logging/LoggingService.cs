using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Infrastructure.Logging
{
    /// <summary>
    /// خدمة Logging مركزية - Centralized Logging Service
    /// تسجل جميع العمليات: Requests, Responses, Errors, Database Operations
    /// </summary>
    public class LoggingService : ILoggingService
    {
        private readonly ILogger<LoggingService> _logger;

        public LoggingService(ILogger<LoggingService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// تسجيل معلومات عامة
        /// </summary>
        public void LogInformation(string message, params object[] args)
        {
            _logger.LogInformation(message, args);
        }

        /// <summary>
        /// تسجيل تحذير
        /// </summary>
        public void LogWarning(string message, params object[] args)
        {
            _logger.LogWarning(message, args);
        }

        /// <summary>
        /// تسجيل خطأ
        /// </summary>
        public void LogError(Exception exception, string message, params object[] args)
        {
            _logger.LogError(exception, message, args);
        }

        /// <summary>
        /// تسجيل خطأ حرج
        /// </summary>
        public void LogCritical(Exception exception, string message, params object[] args)
        {
            _logger.LogCritical(exception, message, args);
        }

        /// <summary>
        /// تسجيل عملية قاعدة بيانات
        /// </summary>
        public void LogDatabaseOperation(string operation, string entityName, long? entityId = null)
        {
            var message = entityId.HasValue
                ? $"Database Operation: {operation} on {entityName} with ID: {entityId}"
                : $"Database Operation: {operation} on {entityName}";

            _logger.LogInformation(message);
        }

        /// <summary>
        /// تسجيل طلب API
        /// </summary>
        public void LogApiRequest(string method, string path, string userId = null)
        {
            var message = userId != null
                ? $"API Request: {method} {path} by User: {userId}"
                : $"API Request: {method} {path}";

            _logger.LogInformation(message);
        }

        /// <summary>
        /// تسجيل استجابة API
        /// </summary>
        public void LogApiResponse(string method, string path, int statusCode, long elapsedMs)
        {
            _logger.LogInformation(
                "API Response: {Method} {Path} - Status: {StatusCode} - Duration: {ElapsedMs}ms",
                method, path, statusCode, elapsedMs);
        }

        /// <summary>
        /// تسجيل أداء العملية
        /// </summary>
        public async Task<T> LogPerformanceAsync<T>(string operationName, Func<Task<T>> operation)
        {
            var stopwatch = Stopwatch.StartNew();
            try
            {
                var result = await operation();
                stopwatch.Stop();

                _logger.LogInformation(
                    "Performance: {OperationName} completed in {ElapsedMs}ms",
                    operationName, stopwatch.ElapsedMilliseconds);

                // تحذير إذا كانت العملية بطيئة (أكثر من 1000ms)
                if (stopwatch.ElapsedMilliseconds > 1000)
                {
                    _logger.LogWarning(
                        "Slow Operation: {OperationName} took {ElapsedMs}ms",
                        operationName, stopwatch.ElapsedMilliseconds);
                }

                return result;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex,
                    "Performance: {OperationName} failed after {ElapsedMs}ms",
                    operationName, stopwatch.ElapsedMilliseconds);
                throw;
            }
        }
    }

    /// <summary>
    /// واجهة خدمة Logging
    /// </summary>
    public interface ILoggingService
    {
        void LogInformation(string message, params object[] args);
        void LogWarning(string message, params object[] args);
        void LogError(Exception exception, string message, params object[] args);
        void LogCritical(Exception exception, string message, params object[] args);
        void LogDatabaseOperation(string operation, string entityName, long? entityId = null);
        void LogApiRequest(string method, string path, string userId = null);
        void LogApiResponse(string method, string path, int statusCode, long elapsedMs);
        Task<T> LogPerformanceAsync<T>(string operationName, Func<Task<T>> operation);
    }
}
