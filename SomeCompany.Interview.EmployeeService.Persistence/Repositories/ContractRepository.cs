using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions.Contracts;
using SomeCompany.Interview.EmployeeService.Domain.Models;

namespace SomeCompany.Interview.EmployeeService.Persistence.Repositories
{
    internal class ContractRepository : IContractRepository
    {
        private readonly ImaginaryDataContext _context;

        public ContractRepository(ImaginaryDataContext context)
        {
            _context = context;
        }

        public void EndContract(int employeeId, DateTime contractEndDate)
        {
            var contract = _context.Contracts.FirstOrDefault(x => x.EmployeeId == employeeId);
            if (contract is not null)
                contract.EndDate = contractEndDate;
        }

        public Contract? GetEmployeeContract(int employeeId)
        {
            return _context.Contracts.FirstOrDefault(x => x.EmployeeId == employeeId);
        }

        public void StartContract(int employeeId, DateTime contractStartDate)
        {
            if (HasOpenValidContract(employeeId))
                throw new ContractExistsException(employeeId);

            var contract = new Contract
            {
                Id = GenerateId(),
                EmployeeId = employeeId,
                StartDate = contractStartDate
            };

            _context.Contracts.Add(contract);
        }

        private bool HasOpenValidContract(int employeeId)
        {
            var existingContract = _context.Contracts.FirstOrDefault(x => x.EmployeeId == employeeId);

            if (existingContract is not null 
                && !existingContract.StartDate.Equals(default)
                && existingContract.EndDate is null)
                return true;
            
            return false;
        }

        /// <summary>
        /// Dummy emulation of generated unique incremental ID
        /// </summary>
        /// <returns></returns>
        private int GenerateId()
        {
            if (!_context.Contracts.Any())
                return 1;

            return _context.Contracts
                .Select(x => x.Id)
                .Max() + 1;
        }
    }
}
