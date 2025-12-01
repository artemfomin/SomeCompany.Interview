using FluentAssertions;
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

namespace SomeCompany.Interview.EmployeeService.Api.Tests.ExceptionHandling
{
    public class ExceptionHandlingDefaultStrategyTests
    {
        private readonly ExceptionHandlingDefaultStrategy<Exception> _strategy = new();

        [Fact(DisplayName = "Executes without data")]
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

            actionContext.HttpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        }

        [Fact(DisplayName = "Executes with data")]
        public async Task ExecutesWithData()
        {
            var actionContext = new ActionContext()
            {
                HttpContext = new DefaultHttpContext(),
                RouteData = new RouteData(),
                ActionDescriptor = new ActionDescriptor()
            };

            var exception = new Exception();
            exception.Data.Add("1", "2");

            var exceptionContext = new ExceptionContext(actionContext, new List<IFilterMetadata>())
            {
                Exception = exception
            };

            await _strategy.ExecuteAsync(exceptionContext);

            actionContext.HttpContext.Response.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        }
    }
}
