using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using SomeCompany.Interview.EmployeeService.Persistence.Entities;
using SomeCompany.Interview.EmployeeService.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Persistence.Tests.Repositories
{
    public class EmployeeMonthlyReportsRepositoryTests
    {
        private ImaginaryDataContext Context => new();

        [Fact(DisplayName = "Gets monthly report")]
        public void GetsMonthluReport()
        {
            var context = Context;
            var repository = new EmployeeMonthlyReportsRepository(context);

            var addedReport = new EmployeeTimeReport
            {
                EmployeeId = 1,
                Date = DateTime.Now,
                TimeReported = TimeSpan.FromMinutes(90)
            };

            var addedEmployee = new Employee
            {
                Id = 1,
                FullName = "Joe First",
                HourlySalary = 20
            };

            context.ActiveEmployees.Add(addedEmployee);
            context.TimeReports.Add(addedReport);

            var dateFrom = DateTime.Now.AddDays(-3);
            var dateTo = DateTime.Now.AddDays(3);

            var result = repository.GetMonthlyReport(dateFrom, dateTo);

            result.Should().NotBeNull();
            result.Should().HaveCount(1);
            result.First().Salary.Should().Be(30);
        }

        [Fact]
        public void ReportsTime()
        {
            var context = Context;
            var repository = new EmployeeMonthlyReportsRepository(context);

            var addedEmployee = new Employee
            {
                Id = 1,
                FullName = "Joe First",
                HourlySalary = 20
            };

            context.ActiveEmployees.Add(addedEmployee);

            var reportDate = DateTime.Now;

            repository.ReportHours(addedEmployee.Id, reportDate, 1, 30);

            context.TimeReports.Should().HaveCount(1);
            context.TimeReports.First().EmployeeId.Should().Be(addedEmployee.Id);
            context.TimeReports.First().Date.Should().Be(reportDate);
            context.TimeReports.First().TimeReported.Should().Be(TimeSpan.FromMinutes(90));
        }
    }
}
