using Neosoft.Entities.Model;
using System.Collections.Generic;

namespace Neosoft.Application.IService
{
    public interface IEmployeeService
    {
        List<EmployeeDto> GetAll(string search, int page, int size);
        void Insert(EmployeeDto emp);
        void Update(EmployeeDto emp);
        ApiResponse Delete(int id);
        List<CommonDropdown> GetCountries();
        List<CommonDropdown> GetStates(int countryId);
        List<CommonDropdown> GetCities(int stateId);
        ApiResponse CheckDuplicate(EmployeeDto emp);
    }
}
