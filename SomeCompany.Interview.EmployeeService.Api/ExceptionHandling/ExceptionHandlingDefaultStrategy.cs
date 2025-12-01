using SomeCompany.Interview.EmployeeService.Api.ExceptionHandling.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace SomeCompany.Interview.EmployeeService.Api.Infrastructure.ExceptionHandling
{
    public class ExceptionHandlingDefaultStrategy<TException> : IExceptionHandlingStrategy<TException>
        where TException : Exception
    {
        public virtual HttpStatusCode Status => HttpStatusCode.BadRequest;

        public async virtual Task ExecuteAsync(ExceptionContext context)
        {
            ConfigureResponse(context);
        }

        protected virtual void ConfigureResponse(ExceptionContext context, Action<ExceptionResult>? configureContext = default)
        {
            context.ExceptionHandled = true;

            var result = new ExceptionResult
            {
                Code = (int)Status,
                Message = context.Exception.Message,
                Data = ConvertData(context.Exception)
            };

            if (configureContext is not null)
                configureContext(result);

            context.Result = new JsonResult(result);
            context.HttpContext.Response.StatusCode = (int)Status;
        }

        private IDictionary<object, object?> ConvertData(Exception ex)
        {
            var result = new Dictionary<object, object?>();
            if (ex.Data.Count > 0)
            {                
                foreach (var item in ex.Data.Keys)
                    result.Add(item, ex.Data[item]);
            }
            return result;
            
        }
    }
}
