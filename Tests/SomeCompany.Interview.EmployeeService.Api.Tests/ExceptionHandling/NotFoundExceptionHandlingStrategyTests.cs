using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Api.ExceptionHandling.Core;
using SomeCompany.Interview.EmployeeService.Api.Infrastructure.ExceptionHandling;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Api.Tests.ExceptionHandling.Core
{
    public class NotFoundExceptionHandlingStrategyTests
    {
        private readonly NotFoundExceptionHandlingStrategy<object> _strategy = new();

        [Fact]
        public async Task Executes()
        {
            var actionContext = new ActionContext()
            {
                HttpContext = new DefaultHttpContext(),
                RouteData = new RouteData(),
                ActionDescriptor = new ActionDescriptor()
            };

            var exceptionContext = new ExceptionContext(actionContext, new List<IFilterMetadata>())
            {
                Exception = new Exception()
            };

            await _strategy.ExecuteAsync(exceptionContext);

            actionContext.HttpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.NotFound);
            exceptionContext.Result.Should().NotBeNull();
            var value = (exceptionContext.Result as JsonResult).Value as ExceptionResult;
            value.Should().NotBeNull();
            value.DetailsCode.Should().Be(1);
        }
    }
}
