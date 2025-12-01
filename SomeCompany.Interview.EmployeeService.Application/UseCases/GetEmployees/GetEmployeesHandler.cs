using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using MediatR;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.GetEmployees
{
    internal class GetEmployeesHandler : IRequestHandler<GetEmployeesQuery, Employee[]>
    {
        private IEmployeeRepository EmployeeRepository { get; init; }

        public GetEmployeesHandler(IEmployeeRepository employeeRepository)
        {
            EmployeeRepository = employeeRepository;
        }

        public Task<Employee[]> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(EmployeeRepository.GetEmployees());
        }
    }
}
