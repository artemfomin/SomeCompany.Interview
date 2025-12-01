using SomeCompany.Interview.EmployeeService.Api.Infrastructure.ExceptionHandling;
using SomeCompany.Interview.EmployeeService.Application;
using SomeCompany.Interview.EmployeeService.Persistence;
using SomeCompany.Interview.EmployeeService.Sdk;
using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Api.Configuration
{
    [ExcludeFromCodeCoverage]
    internal static  class DependencyInjectionConfiguration
    {
        internal static WebApplicationBuilder ConfigureServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddControllers(options => {
                options.Filters.Add<ApiExceptionFilter>();
            });
            builder.Services.AddSwaggerServices();
            builder.Services.AddExceptionHandling();

            builder.Services.AddApplication();
            builder.Services.AddPersistence();
            builder.Services.AddCompanyService();

            return builder;
        }
    }
}
