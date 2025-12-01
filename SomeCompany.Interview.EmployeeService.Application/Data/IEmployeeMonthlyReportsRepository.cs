using SomeCompany.Interview.EmployeeService.Domain.Models;
using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Application.Data
{
    public interface IEmployeeMonthlyReportsRepository
    {
        void ReportHours(int employeeId, DateTime dateAndTime, int hours, int minutes);

        EmployeeMonthlyReport[] GetMonthlyReport(DateTime periodStartDate, DateTime periodEndDate);
    }
}
