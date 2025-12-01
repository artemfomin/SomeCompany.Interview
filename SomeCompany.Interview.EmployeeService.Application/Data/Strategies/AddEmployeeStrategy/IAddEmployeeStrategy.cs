using SomeCompany.Interview.EmployeeService.Domain.Models;

namespace SomeCompany.Interview.EmployeeService.Application.Data.Strategies.AddEmployeeStrategy
{
    internal interface IAddEmployeeStrategy
    {
        AddEmployeeStrategyType Type { get; }

        void Execute(Employee employee, DateTime contractStartDate);
    }

    internal enum AddEmployeeStrategyType
    {
        New,
        Returned
    }
}
