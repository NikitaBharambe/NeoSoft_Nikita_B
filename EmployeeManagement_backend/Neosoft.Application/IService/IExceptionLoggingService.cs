using System;

namespace Neosoft.Application.IService
{
    public interface IExceptionLoggingService
    {
        void LogException(Exception exception, string? controllerName, string? actionName, string? path);
    }
}
