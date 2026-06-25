using CoreWebAPI.Models.Entities;
using CoreWebAPI.Models.Respones;

namespace CoreWebAPI.Repositories.Interface
{
    public interface IEmployeeRepository
    {
        Task<int> CreateEmployee(EmployeeEntity employee);
        Task<List<EmployeeRespones>> GetAllEmployee();
    }
}
