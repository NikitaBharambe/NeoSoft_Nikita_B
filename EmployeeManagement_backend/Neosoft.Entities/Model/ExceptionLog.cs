using System;

namespace Neosoft.Entities.Model
{
    public class ExceptionLog
    {
        public int Row_Id { get; set; }
        public int Code { get; set; }
        public string? Message { get; set; }
        public string? ExceptionType { get; set; }
        public string? StackTrace { get; set; }
        public string? InnerException { get; set; }
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public string? Source { get; set; }
        public string? Path { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
