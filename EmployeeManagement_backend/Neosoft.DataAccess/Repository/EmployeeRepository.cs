using Microsoft.Data.SqlClient;
using Neosoft.DataAccess.Helper;
using Neosoft.DataAccess.IRepository;
using Neosoft.Entities.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Neosoft.DataAccess.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly SqlHelper _sql;

        public EmployeeRepository(SqlHelper sql)
        {
            _sql = sql;
        }

        public DataTable GetAll(string search, int page, int size)
        {
            return _sql.GetData("stp_Emp_GetAll", new[]
            {
                new SqlParameter("@Search", string.IsNullOrEmpty(search) ? DBNull.Value : search),
                new SqlParameter("@PageNumber", page),
                new SqlParameter("@PageSize", size)
            });
        }

        public void Insert(EmployeeDto emp)
        {
            _sql.Execute("stp_Emp_Insert", new[]
            {
                new SqlParameter("@FirstName", emp.FirstName),
                new SqlParameter("@LastName", emp.LastName ?? (object)DBNull.Value),
                new SqlParameter("@CountryId", emp.CountryId),
                new SqlParameter("@StateId", emp.StateId),
                new SqlParameter("@CityId", emp.CityId),
                new SqlParameter("@EmailAddress", emp.EmailAddress),
                new SqlParameter("@MobileNumber", emp.MobileNumber),
                new SqlParameter("@PanNumber", emp.PanNumber),
                new SqlParameter("@PassportNumber", emp.PassportNumber),
                new SqlParameter("@ProfileImage", emp.ProfileImage ?? (object)DBNull.Value),
                new SqlParameter("@Gender", emp.Gender),
                new SqlParameter("@IsActive", emp.IsActive),
                new SqlParameter("@DateOfBirth", emp.DateOfBirth),
                new SqlParameter("@DateOfJoinee", emp.DateOfJoinee ?? (object)DBNull.Value)
            });
        }

        public void Update(EmployeeDto emp)
        {
            _sql.Execute("stp_Emp_Update", new[]
            {
                new SqlParameter("@Row_Id", emp.Row_Id),
                new SqlParameter("@FirstName", emp.FirstName),
                new SqlParameter("@LastName", emp.LastName ?? (object)DBNull.Value),
                new SqlParameter("@CountryId", emp.CountryId),
                new SqlParameter("@StateId", emp.StateId),
                new SqlParameter("@CityId", emp.CityId),
                new SqlParameter("@EmailAddress", emp.EmailAddress),
                new SqlParameter("@MobileNumber", emp.MobileNumber),
                new SqlParameter("@PanNumber", emp.PanNumber),
                new SqlParameter("@PassportNumber", emp.PassportNumber),
                new SqlParameter("@ProfileImage", emp.ProfileImage ?? (object)DBNull.Value),
                new SqlParameter("@Gender", emp.Gender),
                new SqlParameter("@IsActive", emp.IsActive),
                new SqlParameter("@DateOfBirth", emp.DateOfBirth),
                new SqlParameter("@DateOfJoinee", emp.DateOfJoinee ?? (object)DBNull.Value)
            });
        }

        public (int Status, string Message) Delete(int id)
        {
            var dt = _sql.GetData("stp_Emp_Delete", new[]
            {
                new SqlParameter("@Row_Id", id)
            });

            if (dt.Rows.Count > 0)
            {
                return (
                    Convert.ToInt32(dt.Rows[0]["Status"]),
                    dt.Rows[0]["Message"].ToString()
                );
            }

            return (0, "Something went wrong");
        }

        public List<CommonDropdown> GetCountries()
        {
            return MapDropdowns(_sql.GetData("stp_Emp_GetCountries", null));
        }

        public List<CommonDropdown> GetStates(int countryId)
        {
            return MapDropdowns(_sql.GetData("stp_Emp_GetStates", new[]
            {
                new SqlParameter("@CountryId", countryId)
            }));
        }

        public List<CommonDropdown> GetCities(int stateId)
        {
            return MapDropdowns(_sql.GetData("stp_Emp_GetCities", new[]
            {
                new SqlParameter("@StateId", stateId)
            }));
        }

        public Dictionary<int, string> GetCountryNames()
        {
            var dt = _sql.GetData("SELECT Row_Id, CountryName FROM Country", null, CommandType.Text);
            return MapLookup(dt, "Row_Id", "CountryName");
        }

        public Dictionary<int, string> GetStateNames()
        {
            var dt = _sql.GetData("SELECT Row_Id, StateName FROM State", null, CommandType.Text);
            return MapLookup(dt, "Row_Id", "StateName");
        }

        public Dictionary<int, string> GetCityNames()
        {
            var dt = _sql.GetData("SELECT Row_Id, CityName FROM City", null, CommandType.Text);
            return MapLookup(dt, "Row_Id", "CityName");
        }

        private static Dictionary<int, string> MapLookup(DataTable dt, string idColumn, string nameColumn)
        {
            var lookup = new Dictionary<int, string>();
            if (dt == null)
            {
                return lookup;
            }

            foreach (DataRow row in dt.Rows)
            {
                if (row.Table.Columns.Contains(idColumn) && row.Table.Columns.Contains(nameColumn) && row[idColumn] != DBNull.Value)
                {
                    var id = Convert.ToInt32(row[idColumn]);
                    lookup[id] = row[nameColumn]?.ToString() ?? string.Empty;
                }
            }

            return lookup;
        }

        public ApiResponse CheckDuplicate(EmployeeDto emp)
        {
            var dt = _sql.GetData("stp_Emp_CheckDuplicate", new[]
            {
                new SqlParameter("@EmailAddress", emp.EmailAddress ?? (object)DBNull.Value),
                new SqlParameter("@MobileNumber", emp.MobileNumber ?? (object)DBNull.Value),
                new SqlParameter("@PanNumber", emp.PanNumber ?? (object)DBNull.Value),
                new SqlParameter("@PassportNumber", emp.PassportNumber ?? (object)DBNull.Value),
                new SqlParameter("@Row_Id", emp.Row_Id)
            });

            if (dt.Rows.Count > 0)
            {
                var status = Convert.ToInt32(dt.Rows[0]["Status"]);
                var message = dt.Rows[0]["Message"]?.ToString();
                if (string.IsNullOrWhiteSpace(message))
                {
                    message = "Duplicate data found. Please verify the PAN, email, mobile or passport details.";
                }

                return new ApiResponse
                {
                    Status = status,
                    Message = message
                };
            }

            return new ApiResponse { Status = 1, Message = "No duplicates found" };
        }

        private static List<CommonDropdown> MapDropdowns(DataTable dt)
        {
            var list = new List<CommonDropdown>();
            if (dt == null)
            {
                return list;
            }

            var idColumn = GetColumnName(dt, new[] { "Row_Id", "RowId", "Id", "CountryId", "StateId", "CityId" });
            var nameColumn = GetColumnName(dt, new[] { "Name", "CountryName", "StateName", "CityName", "DropdownName", "Value", "Text", "Label" });

            foreach (DataRow row in dt.Rows)
            {
                var dropdown = new CommonDropdown();

                if (!string.IsNullOrEmpty(idColumn) && row.Table.Columns.Contains(idColumn) && row[idColumn] != DBNull.Value)
                {
                    dropdown.Row_Id = Convert.ToInt32(row[idColumn]);
                }

                if (!string.IsNullOrEmpty(nameColumn) && row.Table.Columns.Contains(nameColumn) && row[nameColumn] != DBNull.Value)
                {
                    dropdown.Name = row[nameColumn].ToString();
                }

                list.Add(dropdown);
            }

            return list;
        }

        private static string? GetColumnName(DataTable dt, string[] candidates)
        {
            foreach (var candidate in candidates)
            {
                if (dt.Columns.Contains(candidate))
                {
                    return candidate;
                }
            }

            var lowerLookup = candidates.Select(x => x.ToLowerInvariant()).ToHashSet();
            var match = dt.Columns.Cast<DataColumn>()
                .FirstOrDefault(col => lowerLookup.Contains(col.ColumnName.ToLowerInvariant()));

            if (match != null)
            {
                return match.ColumnName;
            }

            return dt.Columns.Count >= 2 ? dt.Columns[1].ColumnName : dt.Columns.Count >= 1 ? dt.Columns[0].ColumnName : null;
        }
    }
}
