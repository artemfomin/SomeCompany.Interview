using SomeCompany.Interview.EmployeeService.Api.ExceptionHandling;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Api.Infrastructure.ExceptionHandling
{
    [ExcludeFromCodeCoverage]
    internal static class ExceptionHandlingDIExtensions
    {
        internal static IServiceCollection AddExceptionHandling(this IServiceCollection services)
        {
            services.AddScoped<IExceptionHandlingStrategy<Exception>, ExceptionHandlingDefaultStrategy<Exception>>();
            services.AddScoped<IExceptionHandlingStrategy<RequestValidationException>, ValidationExceptionHandlingStrategy>();
            services.AddScoped<IExceptionHandlingStrategy<NotFoundException<Contract>>, NotFoundExceptionHandlingStrategy<Contract>>();
            services.AddScoped<IExceptionHandlingStrategy<NotFoundException<Employee>>, NotFoundExceptionHandlingStrategy<Employee>>();

            return services;
        }
    }
}
