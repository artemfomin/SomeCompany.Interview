using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours;
using System;
using System.Linq;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Application.Tests.UseCases.ReportHours
{
    public class ReportHoursCommandValidatorTests
    {
        private readonly ReportHoursCommandValidator _validator = new();

        [Fact(DisplayName = "Validates successfully")]
        public void ValidatesSuccessfully()
        {
            var command = new ReportHoursCommand
            {
                Date = DateTime.Now,
                EmployeeId = 1,
                Hours = 1,
                Minutes = 30
            };

            var result = _validator.Validate(command);

            result.Should().NotBeNull();
            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();
        }

        [Fact(DisplayName = "Validation error: empty ID")]
        public void ValidationError_EmptyId()
        {
            var command = new ReportHoursCommand
            {
                Date = DateTime.Now,
                EmployeeId = 0,
                Hours = 1,
                Minutes = 30
            };

            var result = _validator.Validate(command);

            result.Should().NotBeNull();
            result.IsValid.Should().BeFalse();
            result.Errors.Should().HaveCount(1);
            result.Errors.First().PropertyName.Should().Be(nameof(ReportHoursCommand.EmployeeId));
            result.Errors.First().ErrorMessage.Should().Be("Do you want to report hours for invisible man?");
        }

        [Fact(DisplayName = "Validation error: passed date")]
        public void ValidationError_PastDate()
        {
            var command = new ReportHoursCommand
            {
                Date = DateTime.Now.AddDays(-31),
                EmployeeId = 1,
                Hours = 1,
                Minutes = 30
            };

            var result = _validator.Validate(command);

            result.Should().NotBeNull();
            result.IsValid.Should().BeFalse();
            result.Errors.Should().HaveCount(1);
            result.Errors.First().PropertyName.Should().Be(nameof(ReportHoursCommand.Date));
            result.Errors.First().ErrorMessage.Should().Be("Let's imagine we can report not further that 30 days back");
        }

        [Fact(DisplayName = "Validation error: passed date")]
        public void ValidationError_ZeroTime()
        {
            var command = new ReportHoursCommand
            {
                Date = DateTime.Now,
                EmployeeId = 1,
                Hours = 0,
                Minutes = 0
            };

            var result = _validator.Validate(command);

            result.Should().NotBeNull();
            result.IsValid.Should().BeFalse();
            result.Errors.Should().HaveCount(2);
            result.Errors.First().PropertyName.Should().Be(nameof(ReportHoursCommand.Hours));
            result.Errors.First().ErrorMessage.Should().Be("To report time you should report time");
            result.Errors[1].PropertyName.Should().Be(nameof(ReportHoursCommand.Minutes));
            result.Errors[1].ErrorMessage.Should().Be("To report time you should report time");
        }
    }
}
