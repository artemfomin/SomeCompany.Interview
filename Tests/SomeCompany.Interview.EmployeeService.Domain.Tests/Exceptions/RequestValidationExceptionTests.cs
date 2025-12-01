using FluentAssertions;
using FluentValidation.Results;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Domain.Tests.Exceptions
{
    public class RequestValidationExceptionTests
    {
        [Fact(DisplayName = "Creates empty exception")]
        public void CreatesEmptyException()
        {
            var exception = new RequestValidationException();

            exception.Should().NotBeNull();
        }

        [Fact]
        public void CreatesExceptionWithFailures()
        {
            var failures = new List<ValidationFailure>
            {
                new("prop1", "Some failure"),
                new("prop2", "Another failure"),
            };

            var exception = new RequestValidationException(failures);

            exception.Should().NotBeNull();
            exception.Failures.Should().HaveCount(2);
        }
    }
}
