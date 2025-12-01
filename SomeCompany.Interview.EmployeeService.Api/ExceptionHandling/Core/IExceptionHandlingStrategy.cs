using SomeCompany.Interview.EmployeeService.Api.ExceptionHandling.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace SomeCompany.Interview.EmployeeService.Api.Infrastructure.ExceptionHandling
{
    public interface IExceptionHandlingStrategy<in TException> : IExceptionHandlingStrategy
        where TException : Exception
    {
    }

    public interface IExceptionHandlingStrategy
    {
        HttpStatusCode Status { get; }

        Task ExecuteAsync(ExceptionContext context);
    }
}
