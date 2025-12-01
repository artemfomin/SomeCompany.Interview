using SomeCompany.Interview.EmployeeService.Sdk.Adapter;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("SomeCompany.Interview.EmployeeService.Sdk.Tests")]
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]
namespace SomeCompany.Interview.EmployeeService.Sdk
{
    [ExcludeFromCodeCoverage]
    public static class DependencyInjection
    {
        public static IServiceCollection AddCompanyService(this IServiceCollection services)
        {
            services.AddScoped<ICompany, CompanyService>();
            services.AddScoped<ICompanyServiceAdapter, CompanyServiceAdapter>();

            return services;
        }
    }
}