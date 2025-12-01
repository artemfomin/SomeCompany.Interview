using SomeCompany.Interview.EmployeeService.Domain.Models;

namespace SomeCompany.Interview.EmployeeService.Application.Data
{
    public interface IContractRepository
    {
        void StartContract(int employeeId, DateTime contractStartDate);

        void EndContract(int employeeId, DateTime contractEndDate);

        Contract? GetEmployeeContract(int employeeId);
    }
}
