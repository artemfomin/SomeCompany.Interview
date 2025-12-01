using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.GetMonthlyReport;
using SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using SomeCompany.Interview.EmployeeService.Sdk.Adapter;
using Moq;
using System;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Sdk.Tests.Services
{
    public class CompanyServiceAdapterTests
    {
        private readonly Mock<ICompany> _companyMock = new(MockBehavior.Strict);

        private readonly CompanyServiceAdapter _companyAdapterService;

        public CompanyServiceAdapterTests()
        {
            _companyAdapterService = new CompanyServiceAdapter(_companyMock.Object);
        }

        [Fact(DisplayName = "Gets company name")]
        public void GetsCompanyName()
        {
            var name = "Test company";

            _companyMock.SetupGet(x => x.Name)
                .Returns(name);

            var result = _companyAdapterService.Name;

            result.Should().Be(name);
        }

        [Fact(DisplayName = "Gets employees")]
        public void GetsEmployees()
        {
            var employees = new[] { 
                new Employee
                {
                    FullName = "Joe First"
                } 
            };

            _companyMock.SetupGet(x => x.Employees)
                .Returns(employees);

            var result = _companyAdapterService.Employees;

            result.Should().NotBeNull();
        }

        [Fact(DisplayName = "Adds employee")]
        public void AddsEmployees()
        {
            var cmd = new AddEmployeeCommand
            {
                FullName = "Joe First",
                HourlySalary = 100,
                ContractStartDate = DateTime.Now
            };

            _companyMock.Setup(x => x.AddEmployee(
                    It.Is<Employee>(x => x.FullName.Equals(cmd.FullName)
                        && x.HourlySalary.Equals(cmd.HourlySalary)),
                    cmd.ContractStartDate));

            _companyAdapterService.AddEmployee(cmd);

            _companyMock.Verify(x => x.AddEmployee(
                    It.Is<Employee>(x => x.FullName.Equals(cmd.FullName)
                        && x.HourlySalary.Equals(cmd.HourlySalary)),
                    cmd.ContractStartDate), Times.Once());
        }

        [Fact(DisplayName = "Removes employee")]
        public void RemovesEmployee()
        {
            var cmd = new RemoveEmployeeCommand
            {
                Id = 1,
                ContractEndDate = DateTime.Now
            };

            _companyMock.Setup(x => x.RemoveEmployee(
                    cmd.Id,
                    cmd.ContractEndDate)
            );

            _companyAdapterService.RemoveEmployee(cmd);

            _companyMock.Verify(x => x.RemoveEmployee(
                cmd.Id, cmd.ContractEndDate), Times.Once());
        }

        [Fact(DisplayName = "Gets montly reports")]
        public void GetsMonthlyReports()
        {
            var cmd = new GetMonthlyReportQuery
            {
                PeriodStart = DateTime.Now,
                PeriodEnd = DateTime.Now
            };

            _companyMock.Setup(x => x.GetMonthlyReport(
                    cmd.PeriodStart,
                    cmd.PeriodEnd)
                )
                .Returns(Array.Empty<EmployeeMonthlyReport>());

            var result = _companyAdapterService.GetMonthlyReport(cmd);

            _companyMock.Verify(x => x.GetMonthlyReport(
                    cmd.PeriodStart,
                    cmd.PeriodEnd),
            Times.Once());
        }

        [Fact(DisplayName = "Reports hours")]
        public void ReportsHours()
        {
            var cmd = new ReportHoursCommand
            {
                EmployeeId = 1,
                Date = DateTime.Now,
                Hours = 1,
                Minutes = 30,
            };

            _companyMock.Setup(x => x.ReportHours(
                    cmd.EmployeeId,
                    cmd.Date,
                    cmd.Hours,
                    cmd.Minutes)
                );

            _companyAdapterService.ReportHours(cmd);

            _companyMock.Verify(x => x.ReportHours(
                    cmd.EmployeeId,
                    cmd.Date,
                    cmd.Hours,
                    cmd.Minutes),
            Times.Once());
        }
    }
}
