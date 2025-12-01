using SomeCompany.Interview.EmployeeService.Api.ExceptionHandling.Core;
using SomeCompany.Interview.EmployeeService.Api.Infrastructure.ExceptionHandling;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace SomeCompany.Interview.EmployeeService.Api.ExceptionHandling
{
    public class ValidationExceptionHandlingStrategy : ExceptionHandlingDefaultStrategy<RequestValidationException>, IExceptionHandlingStrategy<RequestValidationException>
    {
        public override HttpStatusCode Status => HttpStatusCode.BadRequest;

        public async override Task ExecuteAsync(ExceptionContext context)
        {
            base.ConfigureResponse(context, result => {
                result.DetailsCode = 2;
                result.Data.Add("Errors", ExtractOriginalException(context).Failures);
            });

        }

        private RequestValidationException ExtractOriginalException(ExceptionContext context)
        {
            var aggregateException = context.Exception as AggregateException;
            return aggregateException.InnerExceptions.FirstOrDefault() as RequestValidationException;
        }
    }
}
