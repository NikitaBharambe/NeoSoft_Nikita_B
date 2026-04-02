using Neosoft.Entities.Model;

namespace Neosoft.DAL.Repository
{
    public interface IExceptionLogRepository
    {
        void Save(ExceptionLog log);
    }
}
