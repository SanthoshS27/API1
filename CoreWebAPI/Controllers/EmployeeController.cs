using CoreWebAPI.Models.Requests;
using CoreWebAPI.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoreWebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(EmployeeCreateRequest createRequest)
        {
            if(createRequest == null)
            {
                return BadRequest("Invalid request data.");
            }

            var result = await _employeeService.CreateEmployee(createRequest);

            return Ok(new {
                Message = "Employee created successfully",
                EmployeeId = result
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployee()
        {
            var data = await _employeeService.GetAllEmployee();

            if (data == null || !data.Any())
            {
                return Ok(new
                {
                    Message = "Employee data Not Available",
                    Data = new List<object>()
                });
            }

            return Ok(new
            {
                Message = "Employee get successfully",
                Data = data
            });

        }
    }
}
