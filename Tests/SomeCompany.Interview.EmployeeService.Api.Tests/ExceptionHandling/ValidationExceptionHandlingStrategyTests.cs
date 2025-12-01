using FluentAssertions;
using FluentValidation.Results;
using SomeCompany.Interview.EmployeeService.Api.ExceptionHandling;
using SomeCompany.Interview.EmployeeService.Api.ExceptionHandling.Core;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Api.Tests.ExceptionHandling
{
    public class ValidationExceptionHandlingStrategyTests
    {
        private readonly ValidationExceptionHandlingStrategy _strategy = new();

        [Fact]
        public async Task Executes()
        {
            var actionContext = new ActionContext()
            {
                HttpContext = new DefaultHttpContext(),
                RouteData = new RouteData(),
                ActionDescriptor = new ActionDescriptor()
            };

            var failures = new List<ValidationFailure>
            {
                new ValidationFailure("prop1", "Test message"),
                new ValidationFailure("prop1", "Test message2")
            };

            var exceptionContext = new ExceptionContext(actionContext, new List<IFilterMetadata>())
            {
                Exception = new AggregateException(new RequestValidationException(failures))
            };

            await _strategy.ExecuteAsync(exceptionContext);

            exceptionContext.HttpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
            exceptionContext.Result.Should().NotBeNull();
            var value = (exceptionContext.Result as JsonResult).Value as ExceptionResult;
            value?.Code.Should().Be(400);
            value?.DetailsCode.Should().Be(2);
            value?.Message.Should().Be("One or more errors occurred. (One or more validation failures have occurred.)");
            var propertiesErrors = value.Data["Errors"] as Dictionary<string, string[]>;
            propertiesErrors?.GetValueOrDefault(failures.First().PropertyName).Should().HaveCount(2);
            propertiesErrors?.GetValueOrDefault(failures.First().PropertyName)[0].Should().Be(failures[0].ErrorMessage);
            propertiesErrors?.GetValueOrDefault(failures.First().PropertyName)[1].Should().Be(failures[1].ErrorMessage);
        }
    }
}
