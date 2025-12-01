using SomeCompany.Interview.EmployeeService.Domain.Models;
using SomeCompany.Interview.EmployeeService.Persistence.Entities;

namespace SomeCompany.Interview.EmployeeService.Persistence
{
    internal class ImaginaryDataContext
    {
        public List<Employee> ActiveEmployees { get; set; } = new();

        public List<Employee> ArchivedEmployees { get; set; } = new();

        public List<EmployeeTimeReport> TimeReports { get; set; } = new();

        public List<Contract> Contracts { get; set; } = new();
    }
}
