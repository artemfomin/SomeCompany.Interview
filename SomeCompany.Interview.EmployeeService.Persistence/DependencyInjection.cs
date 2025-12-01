using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("SomeCompany.Interview.EmployeeService.Persistence.Tests")]
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]
namespace SomeCompany.Interview.EmployeeService.Persistence
{
    [ExcludeFromCodeCoverage]
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services)
        {
            services.AddSingleton<ImaginaryDataContext>();

            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IEmployeeMonthlyReportsRepository, EmployeeMonthlyReportsRepository>();
            services.AddScoped<IContractRepository, ContractRepository>();

            return services;
        }
    }
}
