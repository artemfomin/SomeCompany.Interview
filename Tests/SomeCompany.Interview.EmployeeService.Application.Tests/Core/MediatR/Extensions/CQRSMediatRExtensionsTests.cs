using SomeCompany.Interview.EmployeeService.Application.MediatR.Extensions;
using SomeCompany.Interview.EmployeeService.Application.MediatR.Types;
using SomeCompany.Interview.EmployeeService.Application.UseCases.GetEmployees;
using SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using MediatR;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Application.Tests.Core.MediatR.Extensions
{
    public class CQRSMediatRExtensionsTests
    {
        private readonly Mock<IMediator> _mediatorMock = new(MockBehavior.Strict);

        [Fact]
        public async Task SendsQuery()
        {
            _mediatorMock.Setup(x => x.Send(It.IsAny<IQuery<Employee[]>>(), CancellationToken.None))
                .ReturnsAsync(Array.Empty<Employee>());

            await _mediatorMock.Object.SendQuery(new GetEmployeesQuery());

            _mediatorMock.Verify(x => x.Send(It.IsAny<IQuery<Employee[]>>(), CancellationToken.None), Times.Once());
        }

        [Fact]
        public async Task SendsQueryWithCancellationToken()
        {
            var cancellationToken = new CancellationToken();
            _mediatorMock.Setup(x => x.Send(It.IsAny<IQuery<Employee[]>>(), cancellationToken))
                .ReturnsAsync(Array.Empty<Employee>());

            await _mediatorMock.Object.SendQuery(new GetEmployeesQuery());

            _mediatorMock.Verify(x => x.Send(It.IsAny<IQuery<Employee[]>>(), cancellationToken), Times.Once());
        }

        [Fact]
        public async Task SendsCommand()
        {
            _mediatorMock.Setup(x => x.Send(It.IsAny<ICommand<Unit>>(), CancellationToken.None))
                .ReturnsAsync(Unit.Value);

            await _mediatorMock.Object.SendCommand(new ReportHoursCommand());

            _mediatorMock.Verify(x => x.Send(It.IsAny<ICommand<Unit>>(), CancellationToken.None), Times.Once());
        }
    }
}
