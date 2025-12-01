using FluentValidation.Results;
using SomeCompany.Interview.EmployeeService.Api.Infrastructure.ExceptionHandling;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Api.Tests.ExceptionHandling.Core
{
    public class ApiExceptionFilterTests
    {
        private readonly Mock<IExceptionHandlingStrategy<Exception>> _defaultStrategyMock = new(MockBehavior.Strict);
        private readonly Mock<IExceptionHandlingStrategy<NotFoundException<object>>> _notFoundStrategyMock = new(MockBehavior.Strict);
        private readonly Mock<IExceptionHandlingStrategy<RequestValidationException>> _validationStrategyMock = new(MockBehavior.Strict);

        private readonly ApiExceptionFilter _filter;

        public ApiExceptionFilterTests()
        {
            var services = new ServiceCollection();
            services.AddSingleton(_defaultStrategyMock.Object);
            services.AddSingleton(_notFoundStrategyMock.Object);
            services.AddSingleton(_validationStrategyMock.Object);
            var provider = services.BuildServiceProvider();
            _filter = new(provider);
        }

        [Fact(DisplayName = "Handles exception with default strategy")]
        public void HandlesWithDefaultStrategy()
        {
            var actionContext = new ActionContext()
            {
                HttpContext = new DefaultHttpContext(),
                RouteData = new RouteData(),
                ActionDescriptor = new ActionDescriptor()
            };

            var exceptionContext = new ExceptionContext(actionContext, new List<IFilterMetadata>())
            {
                Exception = new ArgumentException("123")
            };

            _defaultStrategyMock.Setup(x => x.ExecuteAsync(exceptionContext))
                .Returns(Task.CompletedTask);

            var result = _filter.OnExceptionAsync(exceptionContext);

            _defaultStrategyMock.Verify(x => x.ExecuteAsync(exceptionContext), Times.Once());
        }

        [Fact(DisplayName = "Handles exception with specified strategy")]
        public void HandlesWithSpecifiedStrategy()
        {
            var actionContext = new ActionContext()
            {
                HttpContext = new DefaultHttpContext(),
                RouteData = new RouteData(),
                ActionDescriptor = new ActionDescriptor()
            };

            var exceptionContext = new ExceptionContext(actionContext, new List<IFilterMetadata>())
            {
                Exception = new NotFoundException<object>("123")
            };

            _notFoundStrategyMock.Setup(x => x.ExecuteAsync(exceptionContext))
                .Returns(Task.CompletedTask);

            var result = _filter.OnExceptionAsync(exceptionContext);

            _notFoundStrategyMock.Verify(x => x.ExecuteAsync(exceptionContext), Times.Once());
            _defaultStrategyMock.Verify(x => x.ExecuteAsync(exceptionContext), Times.Never());
        }

        [Fact(DisplayName = "Handles aggregate exception with specified strategy")]
        public void HandlesAggregateExceptionWithSpecifiedStrategy()
        {
            var actionContext = new ActionContext()
            {
                HttpContext = new DefaultHttpContext(),
                RouteData = new RouteData(),
                ActionDescriptor = new ActionDescriptor()
            };

            var failures = new List<ValidationFailure>
            {
                new ValidationFailure("prop1", "SomeFailure")
            };

            var exceptionContext = new ExceptionContext(actionContext, new List<IFilterMetadata>())
            {
                Exception = new AggregateException(new RequestValidationException(failures))
            };

            _validationStrategyMock.Setup(x => x.ExecuteAsync(exceptionContext))
                .Returns(Task.CompletedTask);

            var result = _filter.OnExceptionAsync(exceptionContext);

            _validationStrategyMock.Verify(x => x.ExecuteAsync(exceptionContext), Times.Once());
            _defaultStrategyMock.Verify(x => x.ExecuteAsync(exceptionContext), Times.Never());
        }
    }
}
