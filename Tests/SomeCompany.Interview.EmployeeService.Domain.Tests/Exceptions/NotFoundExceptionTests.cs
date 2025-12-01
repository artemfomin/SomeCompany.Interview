using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Domain.Tests.Exceptions
{
    public class NotFoundExceptionTests
    {
        [Fact]
        public void MessageCorrect()
        {
            var message = "xUnit message";
            var exception = new NotFoundException<object>(message);

            exception.Message.Should().Be($"Model of type {typeof(object).Name} not found. {message}");
        }
    }
}
