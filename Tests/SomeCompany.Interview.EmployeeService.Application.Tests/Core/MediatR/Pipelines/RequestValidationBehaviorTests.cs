using FluentValidation;
using SomeCompany.Interview.EmployeeService.Application.MediatR.Pipelines;
using SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions;
using MediatR;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Application.Tests.Core.MediatR.Pipelines
{
    public class RequestValidationBehaviorTests
    {
        private readonly IEnumerable<IValidator<AddEmployeeCommand>> _validators = new List<IValidator<AddEmployeeCommand>>
        {
            new AddEmployeeCommandValidator()
        };

        private readonly Mock<RequestHandlerDelegate<Unit>> _handler = new(MockBehavior.Strict);

        private readonly RequestValidationBehavior<AddEmployeeCommand, Unit> _behavior;

        public RequestValidationBehaviorTests()
        {
            _behavior = new(_validators);
        }

        [Fact(DisplayName = "Validates without errors")]
        public async Task ValidatesWithoutErrors()
        {
            var command = new AddEmployeeCommand
            {
                FullName = "Joe First",
                ContractStartDate = DateTime.Now,
                HourlySalary = 100
            };

            _handler.Setup(x => x.Invoke())
                .ReturnsAsync(Unit.Value);

            await _behavior.Handle(command, CancellationToken.None, _handler.Object);

            _handler.Verify(x => x.Invoke(), Times.Once());
        }

        [Fact(DisplayName = "Validates with errors")]
        public async Task ValidatesWithErrors()
        {
            var command = new AddEmployeeCommand
            {
                FullName = "Joe First",
                ContractStartDate = DateTime.Now,
                HourlySalary = 0
            };

            _handler.Setup(x => x.Invoke())
                .ReturnsAsync(Unit.Value);

            await Assert.ThrowsAsync<RequestValidationException>(async () => await _behavior.Handle(command, CancellationToken.None, _handler.Object));

            _handler.Verify(x => x.Invoke(), Times.Never());
        }
    }
}
