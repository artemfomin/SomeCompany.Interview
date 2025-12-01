using SomeCompany.Interview.EmployeeService.Application.MediatR.Extensions;
using SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.GetEmployees;
using SomeCompany.Interview.EmployeeService.Application.UseCases.GetMonthlyReport;
using SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using MediatR;

namespace SomeCompany.Interview.EmployeeService.Sdk
{
    internal class CompanyService : ICompany
    {
        private IMediator _mediator;

        public string Name { get; } = "IF Insurance Latvia LLC";

        public Employee[] Employees { get { return GetEmployees(); } }

        public CompanyService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public void AddEmployee(Employee employee, DateTime contractStartDate)
        {
            var command = new AddEmployeeCommand
            {
                FullName = employee.FullName,
                HourlySalary = employee.HourlySalary,
                ContractStartDate = contractStartDate
            };

            AwaitAsyncTask(_mediator.SendCommand(command));
        }

        public EmployeeMonthlyReport[] GetMonthlyReport(DateTime periodStartDate, DateTime periodEndDate)
        {
            var query = new GetMonthlyReportQuery
            {
                PeriodStart = periodStartDate,
                PeriodEnd = periodEndDate
            };

            return AwaitAsyncTask(_mediator.SendQuery(query));
        }

        public void RemoveEmployee(int employeeId, DateTime contractEndDate)
        {
            var command = new RemoveEmployeeCommand
            {
                Id = employeeId,
                ContractEndDate = contractEndDate
            };

            AwaitAsyncTask(_mediator.SendCommand(command));
        }

        public void ReportHours(int employeeId, DateTime dateAndTime, int hours, int minutes)
        {
            var command = new ReportHoursCommand
            {
                EmployeeId = employeeId,
                Date = dateAndTime,
                Hours = hours,
                Minutes = minutes
            };

            AwaitAsyncTask(_mediator.SendCommand(command));
        }

        private Employee[] GetEmployees()
        {
            return AwaitAsyncTask(_mediator.SendQuery(new GetEmployeesQuery()));
        }

        private TResult AwaitAsyncTask<TResult>(Task<TResult> task)
        {
            task.Wait();
            return task.Result;
        }
    }
}
