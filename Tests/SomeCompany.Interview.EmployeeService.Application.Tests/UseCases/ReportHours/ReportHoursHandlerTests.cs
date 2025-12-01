using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Application.Tests.UseCases.ReportHours
{
    public class ReportHoursHandlerTests
    {
        private readonly Mock<IEmployeeRepository> _employeeRepositoryMock = new(MockBehavior.Strict);
        private readonly Mock<IEmployeeMonthlyReportsRepository> _reportsRepositoryMock = new(MockBehavior.Strict);

        private readonly ReportHoursHandler _handler;

        public ReportHoursHandlerTests()
        {
            _handler = new(_reportsRepositoryMock.Object, _employeeRepositoryMock.Object);
        }

        [Fact(DisplayName = "Reports hours successfully")]
        public async Task ReportsHours()
        {
            var command = new ReportHoursCommand
            {
                EmployeeId = 1,
                Date = DateTime.Now,
                Hours = 1,
                Minutes = 30,
            };

            _employeeRepositoryMock.Setup(x => x.Exists(command.EmployeeId))
                .Returns(true);
            _reportsRepositoryMock.Setup(x => x.ReportHours(command.EmployeeId, command.Date,
                command.Hours, command.Minutes));

            await _handler.Handle(command, CancellationToken.None);

            _employeeRepositoryMock.Verify(x => x.Exists(command.EmployeeId), Times.Once());
            _reportsRepositoryMock.Verify(x => x.ReportHours(command.EmployeeId, command.Date,
                command.Hours, command.Minutes), Times.Once());
        }

        [Fact(DisplayName = "Reports hours error: employee doesn't exist")]
        public async Task ReportsHoursError_EmployeeNotFound()
        {
            var command = new ReportHoursCommand
            {
                EmployeeId = 1,
                Date = DateTime.Now,
                Hours = 1,
                Minutes = 30,
            };

            _employeeRepositoryMock.Setup(x => x.Exists(command.EmployeeId))
                .Returns(false);

            await Assert.ThrowsAsync<NotFoundException<Employee>>(async() => await _handler.Handle(command, CancellationToken.None));

            _employeeRepositoryMock.Verify(x => x.Exists(command.EmployeeId), Times.Once());
            _reportsRepositoryMock.Verify(x => x.ReportHours(command.EmployeeId, command.Date,
                command.Hours, command.Minutes), Times.Never());
        }
    }
}
