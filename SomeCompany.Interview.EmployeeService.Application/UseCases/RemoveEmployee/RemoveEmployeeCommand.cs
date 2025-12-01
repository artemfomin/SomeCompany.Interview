using SomeCompany.Interview.EmployeeService.Application.MediatR.Types;
using MediatR;
using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee
{
    [ExcludeFromCodeCoverage]
    public class RemoveEmployeeCommand : ICommand<Unit>
    {
        public int Id { get; set; }

        public DateTime ContractEndDate { get; set; }
    }
}
