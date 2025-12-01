namespace SomeCompany.Interview.EmployeeService.Domain.Exceptions.Contracts
{
    public class ContractExistsException : Exception
    {
        public ContractExistsException(int employeeId) 
            : base($"Open contract for employee {employeeId} already exists. Cannot open more than one")
        {
        }
    }
}
