using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using SomeCompany.Interview.EmployeeService.Persistence.Entities;

namespace SomeCompany.Interview.EmployeeService.Persistence.Repositories
{
    internal class EmployeeMonthlyReportsRepository : IEmployeeMonthlyReportsRepository
    {
        private readonly ImaginaryDataContext _context;

        public EmployeeMonthlyReportsRepository(ImaginaryDataContext context)
        {
            _context = context;
        }

        public EmployeeMonthlyReport[] GetMonthlyReport(DateTime periodStartDate, DateTime periodEndDate)
        {
            return _context.TimeReports
                .Where(x => x.Date.Month >= periodStartDate.Month && x.Date.Year >= periodStartDate.Year 
                        && x.Date.Month <= periodEndDate.Month && x.Date.Year <= periodEndDate.Year)
                .GroupBy(x => new 
                {
                    x.EmployeeId,
                    x.Date.Month,
                    x.Date.Year
                })
                .Select(x => new EmployeeMonthlyReport
                {
                    EmployeeId = x.Key.EmployeeId,
                    Month = x.Key.Month,
                    Year = x.Key.Year,
                    Salary = CalculateSalaryForEmployee(x.Key.EmployeeId, x.ToList())
                })
                .ToArray();
        }

        public void ReportHours(int employeeId, DateTime dateAndTime, int hours, int minutes)
        {
            var report = new EmployeeTimeReport
            {
                EmployeeId = employeeId,
                Date = dateAndTime,
                TimeReported = TimeSpan.FromMinutes(hours * 60 + minutes)
            };

            _context.TimeReports.Add(report); 
        }

        private decimal CalculateSalaryForEmployee(int employeeId, IList<EmployeeTimeReport> reports)
        {
            var hourlyRate = _context.ActiveEmployees.First(x => x.Id.Equals(employeeId)).HourlySalary;

            return reports.Sum(x => (decimal)x.TimeReported.TotalHours * hourlyRate);
        }
    }
}
