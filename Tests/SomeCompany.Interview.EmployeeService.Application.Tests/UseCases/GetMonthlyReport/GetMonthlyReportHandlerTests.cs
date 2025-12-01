using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Application.UseCases.GetMonthlyReport;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using Moq;
using System;
using System.Threading;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Application.Tests.UseCases.GetMonthlyReport
{
    public class GetMonthlyReportHandlerTests
    {
        private readonly Mock<IEmployeeMonthlyReportsRepository> _repositoryMock = new(MockBehavior.Strict);

        private readonly GetMonthlyReportHandler _handler;

        public GetMonthlyReportHandlerTests()
        {
            _handler = new(_repositoryMock.Object);
        }

        [Fact]
        public void Handles()
        {
            var startDate = DateTime.Now.AddDays(-3);
            var endDate = DateTime.Now;
            var query = new GetMonthlyReportQuery 
            {
                PeriodStart = startDate,
                PeriodEnd = endDate
            };

            _repositoryMock.Setup(x => x.GetMonthlyReport(startDate, endDate))
                .Returns(Array.Empty<EmployeeMonthlyReport>());

            _handler.Handle(query, CancellationToken.None);

            _repositoryMock.Verify(x => x.GetMonthlyReport(startDate, endDate), Times.Once());
        }
    }
}
