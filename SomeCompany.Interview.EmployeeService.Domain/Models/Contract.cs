using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Domain.Models
{
    [ExcludeFromCodeCoverage]
    public class Contract
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}
