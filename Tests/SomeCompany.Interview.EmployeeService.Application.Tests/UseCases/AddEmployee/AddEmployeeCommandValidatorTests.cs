using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee;
using System;
using System.Linq;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Application.Tests.UseCases.AddEmployee
{
    public class AddEmployeeCommandValidatorTests
    {
        private readonly AddEmployeeCommandValidator _validator = new();

        [Fact(DisplayName = "Validation success")]
        public void ValidationSuccess()
        {
            var command = new AddEmployeeCommand
            {
                FullName = "Joe First",
                ContractStartDate = DateTime.Now,
                HourlySalary = 100
            };

            var result = _validator.Validate(command);

            result.Should().NotBeNull();
            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();
        }

        [Fact(DisplayName = "Validation error: empty name")]
        public void ValidationError_EmptyName()
        {
            var command = new AddEmployeeCommand
            {
                FullName = "",
                ContractStartDate = DateTime.Now,
                HourlySalary = 100
            };

            var result = _validator.Validate(command);

            result.Should().NotBeNull();
            result.IsValid.Should().BeFalse();
            result.Errors.Should().HaveCount(1);
            result.Errors.First().PropertyName.Should().Be(nameof(AddEmployeeCommand.FullName));
            result.Errors.First().ErrorMessage.Should().Be("New employee should have a name. Or should we call him(her) just Joe?");
        }

        [Fact(DisplayName = "Validation error: past date")]
        public void ValidationError_PastDate()
        {
            var command = new AddEmployeeCommand
            {
                FullName = "Joe First",
                ContractStartDate = DateTime.Now.AddDays(-1),
                HourlySalary = 100
            };

            var result = _validator.Validate(command);

            result.Should().NotBeNull();
            result.IsValid.Should().BeFalse();
            result.Errors.Should().HaveCount(1);
            result.Errors.First().PropertyName.Should().Be(nameof(AddEmployeeCommand.ContractStartDate));
            result.Errors.First().ErrorMessage.Should().Be("Employed him yesterday and forgot to put " +
                "in the system? Sending email to your boss");
        }

        [Fact(DisplayName = "Validation error: empty salary")]
        public void ValidationError_EmptySalary()
        {
            var command = new AddEmployeeCommand
            {
                FullName = "Joe First",
                ContractStartDate = DateTime.Now,
                HourlySalary = 0
            };

            var result = _validator.Validate(command);

            result.Should().NotBeNull();
            result.IsValid.Should().BeFalse();
            result.Errors.Should().HaveCount(1);
            result.Errors.First().PropertyName.Should().Be(nameof(AddEmployeeCommand.HourlySalary));
            result.Errors.First().ErrorMessage.Should().Be("You don't want this person to work for free, don't you?");
        }
    }
}
