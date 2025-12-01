using SomeCompany.Interview.EmployeeService.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace SomeCompany.Interview.EmployeeService.Api.Infrastructure.ExceptionHandling
{
    public class NotFoundExceptionHandlingStrategy<TModel> : ExceptionHandlingDefaultStrategy<NotFoundException<TModel>>, IExceptionHandlingStrategy<NotFoundException<TModel>>
        where TModel : class
    {
        public override HttpStatusCode Status => HttpStatusCode.NotFound;

        public override async Task ExecuteAsync(ExceptionContext context)
        {
            base.ConfigureResponse(context, result => {
                result.DetailsCode = 1;
            });

        }
    }
}
