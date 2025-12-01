using SomeCompany.Interview.EmployeeService.Application.MediatR.Types;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.GetEmployees
{
    [ExcludeFromCodeCoverage]
    public class GetEmployeesQuery : IQuery<Employee[]>
    {
    }
}
