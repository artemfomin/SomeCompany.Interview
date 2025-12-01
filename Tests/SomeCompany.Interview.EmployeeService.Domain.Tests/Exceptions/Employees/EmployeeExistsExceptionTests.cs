using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions.Employees;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Domain.Tests.Exceptions.Employees
{
    public class EmployeeExistsExceptionTests
    {
        [Fact]
        public void MessageCorrect()
        {
            var employeeName = "Joe";
            var exception = new EmployeeExistsException(employeeName);

            exception.Message.Should().Be($"Employee with name {employeeName} already exists");
        }
    }
}
