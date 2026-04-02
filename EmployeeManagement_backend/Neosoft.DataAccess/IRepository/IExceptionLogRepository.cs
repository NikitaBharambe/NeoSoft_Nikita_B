using Neosoft.Entities.Model;

namespace Neosoft.DataAccess.IRepository
{
    public interface IExceptionLogRepository
    {
        void Save(ExceptionLog log);
    }
}
