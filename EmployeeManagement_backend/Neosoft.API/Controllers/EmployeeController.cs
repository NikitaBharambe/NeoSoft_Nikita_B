using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Neosoft.Application.IService;
using Neosoft.Application.Services;
using Neosoft.Entities.Model;
using System;
using System.IO;

namespace Neosoft.API.Controllers
{
    [ApiController]
    [Route("api/employee")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        private readonly IWebHostEnvironment _environment;

        public EmployeeController(IEmployeeService service, IWebHostEnvironment environment)
        {
            _service = service;
            _environment = environment;
        }

        [HttpGet("list")]
        [ResponseCache(Duration = 30, Location = ResponseCacheLocation.Client, VaryByQueryKeys = new[] { "search", "page", "size" })]
        public IActionResult GetAll(string search = "", int page = 1, int size = 1000)
        {
            var data = _service.GetAll(search, page, size);

            foreach (var emp in data)
            {
                if (!string.IsNullOrWhiteSpace(emp.ProfileImage) &&
                    !emp.ProfileImage.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    emp.ProfileImageUrl = $"{Request.Scheme}://{Request.Host}/Uploads/Employee/{emp.ProfileImage}";
                }
                else if (!string.IsNullOrWhiteSpace(emp.ProfileImageUrl) &&
                         !emp.ProfileImageUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    emp.ProfileImageUrl = $"{Request.Scheme}://{Request.Host}/Uploads/Employee/{emp.ProfileImageUrl}";
                }
            }

            return Ok(data);
        }

        [HttpGet("countries")]
        public IActionResult GetCountries()
        {
            return Ok(_service.GetCountries());
        }

        [HttpGet("states/{countryId}")]
        public IActionResult GetStates(int countryId)
        {
            return Ok(_service.GetStates(countryId));
        }

        [HttpGet("cities/{stateId}")]
        public IActionResult GetCities(int stateId)
        {
            return Ok(_service.GetCities(stateId));
        }

        [HttpPost("add")]
        public IActionResult Add([FromForm] EmployeeDto emp, IFormFile? profileFile)
        {
            if (profileFile != null)
            {
                emp.ProfileImage = SaveProfileImage(profileFile);
            }

            var duplicateResponse = _service.CheckDuplicate(emp);
            if (duplicateResponse.Status != 1)
            {
                return BadRequest(new { status = 0, message = duplicateResponse.Message });
            }

            _service.Insert(emp);
            return Ok(new { status = 1, message = "Inserted", data = emp });
        }

        [HttpPut("update")]
        public IActionResult Update([FromForm] EmployeeDto emp, IFormFile? profileFile)
        {
            if (profileFile != null)
            {
                emp.ProfileImage = SaveProfileImage(profileFile);
            }

            var duplicateResponse = _service.CheckDuplicate(emp);
            if (duplicateResponse.Status != 1)
            {
                return BadRequest(new { status = 0, message = duplicateResponse.Message });
            }

            _service.Update(emp);
            return Ok(new { status = 1, message = "Updated", data = emp });
        }

        [HttpPost("check-duplicate")]
        public IActionResult CheckDuplicate([FromBody] EmployeeDto emp)
        {
            try
            {
                var response = _service.CheckDuplicate(emp);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { status = 0, message = ex.Message });
            }
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var result = _service.Delete(id);

            if (result.Status == 1)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        private string SaveProfileImage(IFormFile file)
        {
            var uploads = Path.Combine(_environment.WebRootPath ?? "wwwroot", "Uploads", "Employee");
            Directory.CreateDirectory(uploads);

            var originalFileName = Path.GetFileNameWithoutExtension(file.FileName);
            var extension = Path.GetExtension(file.FileName);
            var sanitizedFileName = string.Concat(originalFileName.Split(Path.GetInvalidFileNameChars()));
            if (string.IsNullOrWhiteSpace(sanitizedFileName))
            {
                sanitizedFileName = "image";
            }

            var uniqueFileName = $"{Guid.NewGuid()}_{sanitizedFileName}{extension}";
            var filePath = Path.Combine(uploads, uniqueFileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            file.CopyTo(stream);

            return uniqueFileName;
        }
    }
}
