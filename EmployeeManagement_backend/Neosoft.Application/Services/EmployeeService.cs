using Microsoft.Extensions.Caching.Memory;
using Neosoft.Application.IService;
using Neosoft.DataAccess.IRepository;
using Neosoft.Entities.Model;
using System;
using System.Collections.Generic;
using System.Data;

namespace Neosoft.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        private readonly IMemoryCache _cache;
        private static readonly TimeSpan EmployeeCacheDuration = TimeSpan.FromSeconds(30);

        public EmployeeService(IEmployeeRepository repo, IMemoryCache cache)
        {
            _repo = repo;
            _cache = cache;
        }

        public List<EmployeeDto> GetAll(string search, int page, int size)
        {
            var cacheKey = BuildCacheKey(search, page, size);
            return _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = EmployeeCacheDuration;
                return BuildEmployeeList(_repo.GetAll(search, page, size));
            });
        }

        public void Insert(EmployeeDto emp) => _repo.Insert(emp);

        public void Update(EmployeeDto emp) => _repo.Update(emp);

        public ApiResponse Delete(int id)
        {
            var result = _repo.Delete(id);
            return new ApiResponse
            {
                Status = result.Status,
                Message = result.Message
            };
        }

        public List<CommonDropdown> GetCountries() => _repo.GetCountries();

        public List<CommonDropdown> GetStates(int countryId) => _repo.GetStates(countryId);

        public List<CommonDropdown> GetCities(int stateId) => _repo.GetCities(stateId);

        public ApiResponse CheckDuplicate(EmployeeDto emp) => _repo.CheckDuplicate(emp);
        
        private static string BuildCacheKey(string search, int page, int size)
        {
            return $"EmployeeList:{search?.Trim().ToLowerInvariant()}:{page}:{size}";
        }

        private List<EmployeeDto> BuildEmployeeList(DataTable dt)
        {
            var list = new List<EmployeeDto>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new EmployeeDto
                {
                    Row_Id = row["Row_Id"] != DBNull.Value ? Convert.ToInt32(row["Row_Id"]) : 0,
                    EmployeeCode = row["EmployeeCode"]?.ToString(),
                    FirstName = row["FirstName"]?.ToString(),
                    LastName = row["LastName"]?.ToString(),
                    EmailAddress = row["EmailAddress"]?.ToString(),
                    MobileNumber = row["MobileNumber"]?.ToString(),
                    PanNumber = row["PanNumber"]?.ToString(),
                    PassportNumber = row["PassportNumber"]?.ToString(),
                    ProfileImage = row["ProfileImage"]?.ToString(),
                    ProfileImageUrl = row["ProfileImage"]?.ToString(),
                    CountryId = row.Table.Columns.Contains("CountryId") && row["CountryId"] != DBNull.Value ? Convert.ToInt32(row["CountryId"]) : 0,
                    StateId = row.Table.Columns.Contains("StateId") && row["StateId"] != DBNull.Value ? Convert.ToInt32(row["StateId"]) : 0,
                    CityId = row.Table.Columns.Contains("CityId") && row["CityId"] != DBNull.Value ? Convert.ToInt32(row["CityId"]) : 0,
                    CountryName = row.Table.Columns.Contains("CountryName") ? row["CountryName"]?.ToString() : null,
                    StateName = row.Table.Columns.Contains("StateName") ? row["StateName"]?.ToString() : null,
                    CityName = row.Table.Columns.Contains("CityName") ? row["CityName"]?.ToString() : null,
                    Gender = row.Table.Columns.Contains("Gender") && row["Gender"] != DBNull.Value ? Convert.ToInt32(row["Gender"]) : 0,
                    IsActive = row.Table.Columns.Contains("IsActive") && row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"]),
                    DateOfBirth = row.Table.Columns.Contains("DateOfBirth") && row["DateOfBirth"] != DBNull.Value ? Convert.ToDateTime(row["DateOfBirth"]) : DateTime.MinValue,
                    DateOfJoinee = row.Table.Columns.Contains("DateOfJoinee") && row["DateOfJoinee"] != DBNull.Value ? Convert.ToDateTime(row["DateOfJoinee"]) : null
                });
            }

            FillMissingLocationNames(list);
            return list;
        }

        private void FillMissingLocationNames(List<EmployeeDto> list)
        {
            if (list == null || list.Count == 0)
                return;

            var countryNames = _repo.GetCountryNames();
            var stateNames = _repo.GetStateNames();
            var cityNames = _repo.GetCityNames();

            foreach (var emp in list)
            {
                if (string.IsNullOrWhiteSpace(emp.CountryName) && emp.CountryId > 0 && countryNames.TryGetValue(emp.CountryId, out var cName))
                {
                    emp.CountryName = cName;
                }

                if (string.IsNullOrWhiteSpace(emp.StateName) && emp.StateId > 0 && stateNames.TryGetValue(emp.StateId, out var sName))
                {
                    emp.StateName = sName;
                }

                if (string.IsNullOrWhiteSpace(emp.CityName) && emp.CityId > 0 && cityNames.TryGetValue(emp.CityId, out var ciName))
                {
                    emp.CityName = ciName;
                }
            }
        }
    }
}
