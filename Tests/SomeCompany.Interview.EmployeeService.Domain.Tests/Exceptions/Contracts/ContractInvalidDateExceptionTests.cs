using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions.Contracts;
using System;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Domain.Tests.Exceptions.Contracts
{
    public class ContractInvalidDateExceptionTests
    {
        [Fact]
        public void DataCorrect()
        {
            var employeeId = 1;
            var message = "xUnit message";
            var dateProvided = DateTime.Now;
            var exception = new ContractInvalidDateException(dateProvided, employeeId, message);

            exception.Message.Should().Be(message);
            exception.Data["DateProvided"].Should().Be(dateProvided);
            exception.Data["EmployeeId"].Should().Be(employeeId);
            exception.Data["DateNow"].As<DateTime>().Should().BeAfter(default);
        }
    }
}
