using SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.GetMonthlyReport;
using SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours;
using SomeCompany.Interview.EmployeeService.Domain.Models;

namespace SomeCompany.Interview.EmployeeService.Sdk.Adapter
{
    internal class CompanyServiceAdapter : ICompanyServiceAdapter
    {
        private ICompany Company { get; init; }

        public string Name => Company.Name;

        public Employee[] Employees => Company.Employees;

        public CompanyServiceAdapter(ICompany company)
        {
            Company = company;
        }

        public void AddEmployee(AddEmployeeCommand request)
        {
            var employee = new Employee
            {
                FullName = request.FullName,
                HourlySalary = request.HourlySalary
            };

            Company.AddEmployee(employee, request.ContractStartDate);
        }

        public EmployeeMonthlyReport[] GetMonthlyReport(GetMonthlyReportQuery query)
        {
            return Company.GetMonthlyReport(query.PeriodStart, query.PeriodEnd);
        }

        public void RemoveEmployee(RemoveEmployeeCommand request)
        {
            Company.RemoveEmployee(request.Id, request.ContractEndDate);
        }

        public void ReportHours(ReportHoursCommand command)
        {
            Company.ReportHours(command.EmployeeId, command.Date, command.Hours, command.Minutes);
        }
    }
}
