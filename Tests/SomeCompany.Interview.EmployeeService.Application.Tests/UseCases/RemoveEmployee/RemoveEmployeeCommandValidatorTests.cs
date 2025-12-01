using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee;
using System;
using System.Linq;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Application.Tests.UseCases.RemoveEmployee
{
    public class RemoveEmployeeCommandValidatorTests
    {
        private readonly RemoveEmployeeCommandValidator _validator = new();

        [Fact(DisplayName = "Validates successfully")]
        public void ValidatesSuccessfully()
        {
            var command = new RemoveEmployeeCommand
            {
                Id = 1,
                ContractEndDate = DateTime.Now
            };

            var result = _validator.Validate(command);

            result.Should().NotBeNull();
            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();
        }

        [Fact(DisplayName = "Validation error with empty ID")]
        public void ValidatesWithErrors_IdEmpty()
        {
            var command = new RemoveEmployeeCommand
            {
                Id = 0,
                ContractEndDate = DateTime.Now
            };

            var result = _validator.Validate(command);

            result.Should().NotBeNull();
            result.IsValid.Should().BeFalse();
            result.Errors.Should().HaveCount(1);
            result.Errors.First().PropertyName.Should().Be(nameof(RemoveEmployeeCommand.Id));
            result.Errors.First().ErrorMessage.Should().Be("Trying to fire an invisible man? If not ID shouldn't be empty");
        }

        [Fact(DisplayName = "Validation error with passed contract date")]
        public void ValidatesWithErrors_PastDate()
        {
            var command = new RemoveEmployeeCommand
            {
                Id = 1,
                ContractEndDate = DateTime.Now.AddDays(-1)
            };

            var result = _validator.Validate(command);

            result.Should().NotBeNull();
            result.IsValid.Should().BeFalse();
            result.Errors.Should().HaveCount(1);
            result.Errors.First().PropertyName.Should().Be(nameof(RemoveEmployeeCommand.ContractEndDate));
            result.Errors.First().ErrorMessage.Should().Be("You can't fire this person in the past");
        }
    }
}
