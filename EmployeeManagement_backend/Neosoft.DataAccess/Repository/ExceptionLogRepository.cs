using Microsoft.Data.SqlClient;
using Neosoft.DataAccess.Helper;
using Neosoft.DataAccess.IRepository;
using Neosoft.Entities.Model;
using System.Data;

namespace Neosoft.DataAccess.Repository
{
    public class ExceptionLogRepository : IExceptionLogRepository
    {
        private readonly SqlHelper _sql;

        public ExceptionLogRepository(SqlHelper sql)
        {
            _sql = sql;
        }

        public void Save(ExceptionLog log)
        {
            _sql.Execute(
                "INSERT INTO ExceptionLog (Code, Message, ExceptionType, StackTrace, InnerException, ControllerName, ActionName, Source, Path, CreatedDate) " +
                "VALUES (@Code, @Message, @ExceptionType, @StackTrace, @InnerException, @ControllerName, @ActionName, @Source, @Path, @CreatedDate)",
                new[]
                {
                    new SqlParameter("@Code", log.Code),
                    new SqlParameter("@Message", log.Message ?? (object)DBNull.Value),
                    new SqlParameter("@ExceptionType", log.ExceptionType ?? (object)DBNull.Value),
                    new SqlParameter("@StackTrace", log.StackTrace ?? (object)DBNull.Value),
                    new SqlParameter("@InnerException", log.InnerException ?? (object)DBNull.Value),
                    new SqlParameter("@ControllerName", log.ControllerName ?? (object)DBNull.Value),
                    new SqlParameter("@ActionName", log.ActionName ?? (object)DBNull.Value),
                    new SqlParameter("@Source", log.Source ?? (object)DBNull.Value),
                    new SqlParameter("@Path", log.Path ?? (object)DBNull.Value),
                    new SqlParameter("@CreatedDate", log.CreatedDate)
                },
                CommandType.Text);
        }
    }
}
