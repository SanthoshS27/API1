using CoreWebAPI.Models.Requests;
using CoreWebAPI.Models.Respones;

namespace CoreWebAPI.Services.Interface
{
    public interface IEmployeeService
    {
        Task<int> CreateEmployee(EmployeeCreateRequest request);
        Task<List<EmployeeRespones>> GetAllEmployee();
    }
}
