using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Neosoft.Entities.Model
{
    public class EmployeeDto
    {
        public int Row_Id { get; set; }
        public string? EmployeeCode { get; set; }
        public required string FirstName { get; set; }
        public string? LastName { get; set; }

        public int CountryId { get; set; }
        public int StateId { get; set; }
        public int CityId { get; set; }

        public string? CountryName { get; set; }
        public string? StateName { get; set; }
        public string? CityName { get; set; }
        public string? ProfileImageUrl { get; set; }

        public required string EmailAddress { get; set; }
        public required string MobileNumber { get; set; }
        public required string PanNumber { get; set; }
        public required string PassportNumber { get; set; }

        public string? ProfileImage { get; set; }

        public int Gender { get; set; }
        public bool IsActive { get; set; }

        public DateTime DateOfBirth { get; set; }
        public DateTime? DateOfJoinee { get; set; }
    }
}
