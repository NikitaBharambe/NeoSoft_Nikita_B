using Neosoft.Entities.Model;
using System.Collections.Generic;
using System.Data;

namespace Neosoft.DataAccess.IRepository
{
    public interface IEmployeeRepository
    {
        DataTable GetAll(string search, int page, int size);
        void Insert(EmployeeDto emp);
        void Update(EmployeeDto emp);
        (int Status, string Message) Delete(int id);
        List<CommonDropdown> GetCountries();
        List<CommonDropdown> GetStates(int countryId);
        List<CommonDropdown> GetCities(int stateId);
        Dictionary<int, string> GetCountryNames();
        Dictionary<int, string> GetStateNames();
        Dictionary<int, string> GetCityNames();
        ApiResponse CheckDuplicate(EmployeeDto emp);
    }
}
