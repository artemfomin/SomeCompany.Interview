using SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.GetEmployees;
using SomeCompany.Interview.EmployeeService.Application.UseCases.GetMonthlyReport;
using SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using MediatR;
using Moq;
using System;
using System.Threading;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Sdk.Tests.Services
{
    public class CompanyServiceTests
    {
        private readonly Mock<IMediator> _mediatorMock = new(MockBehavior.Strict);

        private readonly CompanyService _companyService;

        public CompanyServiceTests()
        {
            _companyService = new CompanyService(_mediatorMock.Object);
        }

        [Fact(DisplayName = "Adds employee")]
        public void AddsEmployee()
        {
            var employee = new Employee
            {
                FullName = "Joe First",
                HourlySalary = 100
            };

            var contractStartDate = DateTime.Now;

            _mediatorMock.Setup(x => x.Send(It.Is<AddEmployeeCommand>(cmd => 
                    cmd.FullName.Equals(employee.FullName) &&
                    cmd.HourlySalary.Equals(employee.HourlySalary) &&
                    cmd.ContractStartDate.Equals(contractStartDate)
                ), CancellationToken.None))
                .ReturnsAsync(Unit.Value);

            _companyService.AddEmployee(employee, contractStartDate);

            _mediatorMock.Verify(x => x.Send(It.Is<AddEmployeeCommand>(cmd =>
                    cmd.FullName.Equals(employee.FullName) &&
                    cmd.HourlySalary.Equals(employee.HourlySalary) &&
                    cmd.ContractStartDate.Equals(contractStartDate)
                ), CancellationToken.None), Times.Once());
        }

        [Fact(DisplayName = "Gets montly report")]
        public void GetsMonthlyReport()
        {
            var dateFrom = DateTime.Now;
            var dateTo = DateTime.Now;

            _mediatorMock.Setup(x => x.Send(It.Is<GetMonthlyReportQuery>(cmd =>
                    cmd.PeriodStart.Equals(dateFrom) &&
                    cmd.PeriodEnd.Equals(dateTo)
                ), CancellationToken.None))
                .ReturnsAsync(Array.Empty<EmployeeMonthlyReport>());

            _companyService.GetMonthlyReport(dateFrom, dateTo);

            _mediatorMock.Verify(x => x.Send(It.Is<GetMonthlyReportQuery>(cmd =>
                    cmd.PeriodStart.Equals(dateFrom) &&
                    cmd.PeriodEnd.Equals(dateTo)
                ), CancellationToken.None), Times.Once());
        }

        [Fact(DisplayName = "Removes employee")]
        public void RemovesEmployee()
        {
            var emoployeeId = 1;
            var contractDendDate = DateTime.Now;

            _mediatorMock.Setup(x => x.Send(It.Is<RemoveEmployeeCommand>(cmd =>
                    cmd.Id.Equals(emoployeeId) &&
                    cmd.ContractEndDate.Equals(contractDendDate)
                ), CancellationToken.None))
                .ReturnsAsync(Unit.Value);

            _companyService.RemoveEmployee(emoployeeId, contractDendDate);

            _mediatorMock.Verify(x => x.Send(It.Is<RemoveEmployeeCommand>(cmd =>
                    cmd.Id.Equals(emoployeeId) &&
                    cmd.ContractEndDate.Equals(contractDendDate)
                ), CancellationToken.None), Times.Once());
        }

        [Fact(DisplayName = "Reports hours")]
        public void ReportsHours()
        {
            var emoployeeId = 1;
            var reportDate = DateTime.Now;
            var hours = 3;
            var minutes = 30;

            _mediatorMock.Setup(x => x.Send(It.Is<ReportHoursCommand>(cmd =>
                    cmd.EmployeeId.Equals(emoployeeId) &&
                    cmd.Date.Equals(reportDate) &&
                    cmd.Hours.Equals(hours) &&
                    cmd.Minutes.Equals(minutes)
                ), CancellationToken.None))
                .ReturnsAsync(Unit.Value);

            _companyService.ReportHours(emoployeeId, reportDate, hours, minutes);

            _mediatorMock.Verify(x => x.Send(It.Is<ReportHoursCommand>(cmd =>
                    cmd.EmployeeId.Equals(emoployeeId) &&
                    cmd.Date.Equals(reportDate) &&
                    cmd.Hours.Equals(hours) &&
                    cmd.Minutes.Equals(minutes)
                ), CancellationToken.None), Times.Once());
        }

        [Fact(DisplayName = "Gets employees")]
        public void GetsEmployees()
        {
            var dateFrom = DateTime.Now;
            var dateTo = DateTime.Now;

            _mediatorMock.Setup(x => x.Send(It.IsAny<GetEmployeesQuery>(), CancellationToken.None))
                .ReturnsAsync(Array.Empty<Employee>());

            var result = _companyService.Employees;

            _mediatorMock.Verify(x => x.Send(It.IsAny<GetEmployeesQuery>(), CancellationToken.None), Times.Once());
        }
    }
}
