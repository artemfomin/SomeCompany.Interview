using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Domain.Models
{
    [ExcludeFromCodeCoverage]
    public class Employee
    {
        /// <summary>
        /// Unique ID of the employee.
        /// </summary>
        public virtual int Id { get; set; }

        /// <summary>
        /// Employee full name.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Hourly salary of worked full hour. Use proportion for time smaller than 1 hour.
        /// </summary>
        public decimal HourlySalary { get; set; }

    }
}
