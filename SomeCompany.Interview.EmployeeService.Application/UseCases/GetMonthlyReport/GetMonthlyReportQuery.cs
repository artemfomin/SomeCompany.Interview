using SomeCompany.Interview.EmployeeService.Application.MediatR.Types;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.GetMonthlyReport
{
    [ExcludeFromCodeCoverage]
    public class GetMonthlyReportQuery : IQuery<EmployeeMonthlyReport[]>
    {
        public DateTime PeriodStart { get; set; }

        public DateTime PeriodEnd { get; set; }
    }
}
