using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions.Contracts;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using MediatR;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee
{
    internal class RemoveEmployeeHandler : IRequestHandler<RemoveEmployeeCommand, Unit>
    {
        private IEmployeeRepository EmployeeRepository { get; init; }
        private IContractRepository ContractRepository { get; init; }

        public RemoveEmployeeHandler(IEmployeeRepository employeeRepository, IContractRepository contractRepository)
        {
            EmployeeRepository = employeeRepository;
            ContractRepository = contractRepository;
        }

        public async Task<Unit> Handle(RemoveEmployeeCommand request, CancellationToken cancellationToken)
        {
            CheckIfValidEmployeeExists(request.Id);
            CheckContractEndDateIsValid(request.Id, request.ContractEndDate);

            EmployeeRepository.RemoveEmployee(request.Id);
            ContractRepository.EndContract(request.Id, request.ContractEndDate);

            return Unit.Value;
        }

        private bool CheckIfValidEmployeeExists(int id)
        {
            if (!EmployeeRepository.Exists(id))
                throw new NotFoundException<Employee>($"ID {id} not present");

            return true;
        }

        private bool CheckContractEndDateIsValid(int employeeId, DateTime contractEndDate)
        {
            var employeeContract = ContractRepository.GetEmployeeContract(employeeId);
            if (employeeContract is null)
                throw new NotFoundException<Contract>($"Employee with ID {employeeId} has no valid contract");

            if (employeeContract.EndDate.HasValue && !employeeContract.EndDate.Equals(default(DateTime)))
                throw new ContractInvalidDateException(contractEndDate, employeeId, $"Contract for employee {employeeId} already closed");

            if (contractEndDate < employeeContract.StartDate)
                throw new ContractInvalidDateException(contractEndDate, employeeId, $"Contract end date can't be less than start date");

            return true;
        }
    }
}
