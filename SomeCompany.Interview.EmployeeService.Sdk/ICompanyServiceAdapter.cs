using SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.GetMonthlyReport;
using SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours;
using SomeCompany.Interview.EmployeeService.Domain.Models;

namespace SomeCompany.Interview.EmployeeService.Sdk
{
    /// <summary>
    /// NB: Double conversion is not necessary here. Just to show pattern usage.
    /// Use case from real life is if we have interface from 3rd party library
    /// and a need to adapt it to application infrastructure
    /// </summary>
    public interface ICompanyServiceAdapter
    {
        string Name { get; }

        Employee[] Employees { get; }

        void AddEmployee(AddEmployeeCommand request);

        void RemoveEmployee(RemoveEmployeeCommand request);

        void ReportHours(ReportHoursCommand command);

        EmployeeMonthlyReport[] GetMonthlyReport(GetMonthlyReportQuery query);
    }
}
