using CoreWebAPI.Data;
using CoreWebAPI.Repositories.Implementation;
using CoreWebAPI.Repositories.Interface;
using CoreWebAPI.Services.Implementation;
using CoreWebAPI.Services.Interface;

namespace CoreWebAPI.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddSingleton<DapperContext>();

            services.AddScoped<IEmployeeService,EmployeeService>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IJwtService,JwtService>();

            return services;
        }
    }
}
