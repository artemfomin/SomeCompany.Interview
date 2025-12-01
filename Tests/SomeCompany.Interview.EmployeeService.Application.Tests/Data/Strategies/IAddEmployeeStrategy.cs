using SomeCompany.Interview.EmployeeService.Domain.Models;
using System;

namespace SomeCompany.Interview.EmployeeService.Application.Tests.Data.Strategies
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
