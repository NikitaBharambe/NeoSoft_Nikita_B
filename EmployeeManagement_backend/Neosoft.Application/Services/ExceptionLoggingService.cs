using Neosoft.Application.IService;
using Neosoft.DataAccess.IRepository;
using Neosoft.Entities.Model;
using System;

namespace Neosoft.Application.Services
{
    public class ExceptionLoggingService : IExceptionLoggingService
    {
        private readonly IExceptionLogRepository _exceptionLogRepository;

        public ExceptionLoggingService(IExceptionLogRepository exceptionLogRepository)
        {
            _exceptionLogRepository = exceptionLogRepository;
        }

        public void LogException(Exception exception, string? controllerName, string? actionName, string? path)
        {
            var log = new ExceptionLog
            {
                Code = exception.HResult,
                Message = exception.Message,
                ExceptionType = exception.GetType().FullName,
                StackTrace = exception.StackTrace,
                InnerException = exception.InnerException?.ToString(),
                ControllerName = controllerName,
                ActionName = actionName,
                Source = exception.Source,
                Path = path,
                CreatedDate = DateTime.UtcNow
            };

            _exceptionLogRepository.Save(log);
        }
    }
}
