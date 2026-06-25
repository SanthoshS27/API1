using CoreWebAPI.Data;
using CoreWebAPI.Models.Entities;
using CoreWebAPI.Models.Respones;
using CoreWebAPI.Repositories.Interface;
using Dapper;
using System.Data;

namespace CoreWebAPI.Repositories.Implementation
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DapperContext _Context;

        public EmployeeRepository(DapperContext Context)
        {
            _Context = Context;
        }

        public async Task<int> CreateEmployee(EmployeeEntity employee)
        {
            using var connection = _Context.CreateConnection();

            var result = await connection.ExecuteScalarAsync<int>(
                "SP_Insert_Employee",
                employee,
                commandType: CommandType.StoredProcedure    
                );

            return result; 
        }

        public async Task<List<EmployeeRespones>> GetAllEmployee()
        {
            using var connection = _Context.CreateConnection();

            var result = await connection.QueryAsync<EmployeeRespones>(
                "SP_GetAll_employee",
                commandType: CommandType.StoredProcedure
                );

            return result.ToList();
        }


    }
}
