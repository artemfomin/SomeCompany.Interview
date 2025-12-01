using AutoMapper;
using FluentValidation;
using SomeCompany.Interview.EmployeeService.Application.Data.Strategies.AddEmployeeStrategy;
using SomeCompany.Interview.EmployeeService.Application.MappingProfiles;
using SomeCompany.Interview.EmployeeService.Application.MediatR.Pipelines;
using SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

[assembly:InternalsVisibleTo("SomeCompany.Interview.EmployeeService.Application.Tests")]
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]
namespace SomeCompany.Interview.EmployeeService.Application
{
    [ExcludeFromCodeCoverage]
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var config = new MapperConfiguration(cfg => {
                cfg.AddProfile<CompanyProfile>();
            });
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddMediatR(Assembly.GetExecutingAssembly());

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestValidationBehavior<,>));

            services.AddScoped<IAddEmployeeStrategy, AddNewEmployeeStrategy>();
            services.AddScoped<IAddEmployeeStrategy, ReturnEmployeeStrategy>();

            services.RegisterValidators();

            return services;
        }

        private static IServiceCollection RegisterValidators(this IServiceCollection services)
        {
             services.AddScoped<IValidator<AddEmployeeCommand>, AddEmployeeCommandValidator>();
             services.AddScoped<IValidator<RemoveEmployeeCommand>, RemoveEmployeeCommandValidator>();
             services.AddScoped<IValidator<ReportHoursCommand>, ReportHoursCommandValidator>();

            return services;
        }
    }
}
