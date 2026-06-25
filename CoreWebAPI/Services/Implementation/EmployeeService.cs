using CoreWebAPI.Models.Entities;
using CoreWebAPI.Models.Requests;
using CoreWebAPI.Models.Respones;
using CoreWebAPI.Repositories.Interface;
using CoreWebAPI.Services.Interface;

namespace CoreWebAPI.Services.Implementation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<int> CreateEmployee(EmployeeCreateRequest request)
        {
            var employee = new EmployeeEntity
            {
                Name = request.Name,
                Age = request.Age,
                PhoneNumber = request.PhoneNumber,
                Address = request.Address,
                DepartmentId = request.DepartmentId,
                Amount = request.SalaryAmount,
                CreatedBy = 66
            };

            var result = await _employeeRepository.CreateEmployee(employee);

            return result;

        }

        public async Task<List<EmployeeRespones>> GetAllEmployee()
        {
            return await _employeeRepository.GetAllEmployee();
        }
    }
}
