using SomeCompany.Interview.EmployeeService.Application.MediatR.Types;
using MediatR;
using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours
{
    [ExcludeFromCodeCoverage]
    public class ReportHoursCommand : ICommand<Unit>
    {
        public int EmployeeId { get; set; }

        public DateTime Date { get; set; }

        public int Hours { get; set; }

        public int Minutes { get; set; }
    }
}
