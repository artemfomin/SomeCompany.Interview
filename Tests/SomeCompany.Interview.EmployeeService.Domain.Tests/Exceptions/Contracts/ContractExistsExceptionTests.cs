using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions.Contracts;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Domain.Tests.Exceptions.Contracts
{
    public class ContractExistsExceptionTests
    {
        [Fact]
        public void MessageCorrect()
        {
            var employeeId = 1;
            var exception = new ContractExistsException(employeeId);

            exception.Message.Should().Be($"Open contract for employee {employeeId} already exists. Cannot open more than one");
        }
    }
}
