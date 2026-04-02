using System;

namespace Neosoft.BAL.Services
{
    public interface IExceptionLoggingService
    {
        void LogException(Exception exception, string? controllerName, string? actionName, string? path);
    }
}
