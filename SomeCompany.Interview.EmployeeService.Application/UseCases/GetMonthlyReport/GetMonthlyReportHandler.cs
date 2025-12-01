using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using MediatR;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.GetMonthlyReport
{
    internal class GetMonthlyReportHandler : IRequestHandler<GetMonthlyReportQuery, EmployeeMonthlyReport[]>
    {
        private IEmployeeMonthlyReportsRepository ReportsRepository { get; init; }

        public GetMonthlyReportHandler(IEmployeeMonthlyReportsRepository reportsRepository)
        {
            ReportsRepository = reportsRepository;
        }

        public Task<EmployeeMonthlyReport[]> Handle(GetMonthlyReportQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(ReportsRepository.GetMonthlyReport(request.PeriodStart, request.PeriodEnd));
        }
    }
}
