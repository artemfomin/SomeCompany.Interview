using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Persistence.Entities
{
    [ExcludeFromCodeCoverage]
    internal class EmployeeTimeReport
    {
        public int EmployeeId { get; set; }

        public DateTime Date { get; set; }

        public TimeSpan TimeReported { get; set; }
    }
}
