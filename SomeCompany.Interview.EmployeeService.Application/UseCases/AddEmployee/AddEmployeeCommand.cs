using SomeCompany.Interview.EmployeeService.Application.MediatR.Types;
using MediatR;
using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee
{
    [ExcludeFromCodeCoverage]
    public class AddEmployeeCommand : ICommand<Unit>
    {
        public string FullName { get; set; }

        public decimal HourlySalary { get; set; }

        public DateTime ContractStartDate { get; set; }
    }
}
