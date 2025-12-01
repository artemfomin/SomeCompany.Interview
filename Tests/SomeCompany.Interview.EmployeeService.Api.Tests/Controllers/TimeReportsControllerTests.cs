using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Api.Controllers;
using SomeCompany.Interview.EmployeeService.Application.UseCases.GetMonthlyReport;
using SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using SomeCompany.Interview.EmployeeService.Sdk;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Api.Tests.Controllers
{
    public class TimeReportsControllerTests
    {
        private readonly Mock<ICompanyServiceAdapter> _companyServiceAdapterMock = new(MockBehavior.Strict);

        private readonly TimeReportsController _controller;

        public TimeReportsControllerTests()
        {
            _controller = new TimeReportsController(_companyServiceAdapterMock.Object);
        }

        [Fact(DisplayName = "Gets employee monthly reports with content")]
        public async Task GetsEmployeeMonthlyReportsWithContent()
        {
            var startDate = DateTime.Now.AddDays(-3);
            var endDate = DateTime.Now;

            var timeReports = new List<EmployeeMonthlyReport>
            {
                new EmployeeMonthlyReport { EmployeeId = 1, Month = 1, Salary = 2500, Year = 1672 },
                new EmployeeMonthlyReport { EmployeeId = 2, Month = 3, Salary = 12500, Year = 2022 }
            };

            _companyServiceAdapterMock.Setup(x => x.GetMonthlyReport(It.Is<GetMonthlyReportQuery>(x => x.PeriodStart.Equals(startDate)
                && x.PeriodEnd.Equals(endDate))))
                .Returns(timeReports.ToArray());

            var execResult = await _controller.GetReports(startDate, endDate);
            var result = execResult.Result as OkObjectResult;
            result.Should().NotBeNull();
            var value = (EmployeeMonthlyReport[])result.Value;

            value.Should().NotBeNull();
            value.Should().HaveCount(2);
            value.First().Year.Should().Be(timeReports.First().Year);
        }

        [Fact(DisplayName = "Gets employee monthly reports with no content")]
        public async Task GetsEmployeeMonthlyReportsWithNoContent()
        {
            var startDate = DateTime.Now.AddDays(-3);
            var endDate = DateTime.Now;

            _companyServiceAdapterMock.Setup(x => x.GetMonthlyReport(It.Is<GetMonthlyReportQuery>(x => x.PeriodStart.Equals(startDate)
                && x.PeriodEnd.Equals(endDate))))
                .Returns(Array.Empty<EmployeeMonthlyReport>());

            var execResult = await _controller.GetReports(startDate, endDate);
            var result = execResult.Result as NoContentResult;
            result.StatusCode.Should().Be((int)HttpStatusCode.NoContent);
        }

        [Fact(DisplayName = "ReportsTime")]
        public async Task ReportsTime()
        {
            var command = new ReportHoursCommand
            {
                EmployeeId = 1,
                Date = DateTime.Now,
                Hours = 1,
                Minutes = 30
            };

            _companyServiceAdapterMock.Setup(x => x.ReportHours(command));

            var execResult = await _controller.ReportTime(command);
            ((NoContentResult)execResult).StatusCode.Should().Be((int)HttpStatusCode.NoContent);
        }
    }
}
