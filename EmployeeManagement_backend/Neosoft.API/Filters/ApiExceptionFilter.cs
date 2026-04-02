using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Neosoft.Application.IService;
using System;

namespace Neosoft.API.Filters
{
    public class ApiExceptionFilter : IExceptionFilter
    {
        private readonly IExceptionLoggingService _loggingService;
        private readonly IWebHostEnvironment _environment;

        public ApiExceptionFilter(IExceptionLoggingService loggingService, IWebHostEnvironment environment)
        {
            _loggingService = loggingService;
            _environment = environment;
        }

        public void OnException(ExceptionContext context)
        {
            try
            {
                var controllerName = context.RouteData.Values["controller"]?.ToString();
                var actionName = context.RouteData.Values["action"]?.ToString();
                var path = context.HttpContext.Request.Path;

                _loggingService.LogException(context.Exception, controllerName, actionName, path);
            }
            catch
            {
                // swallowing logging exceptions to avoid hiding the original error
            }

            var response = new
            {
                status = 0,
                message = _environment.IsDevelopment() ? context.Exception.Message : "An unexpected error occurred. Please contact support."
            };

            context.Result = new ObjectResult(response)
            {
                StatusCode = 500
            };

            context.ExceptionHandled = true;
        }
    }
}
