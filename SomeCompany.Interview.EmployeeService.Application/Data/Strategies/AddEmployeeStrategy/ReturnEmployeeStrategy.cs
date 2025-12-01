using SomeCompany.Interview.EmployeeService.Domain.Models;

namespace SomeCompany.Interview.EmployeeService.Application.Data.Strategies.AddEmployeeStrategy
{
    internal class ReturnEmployeeStrategy : IAddEmployeeStrategy
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IContractRepository _contractRepository;

        public AddEmployeeStrategyType Type { get; } = AddEmployeeStrategyType.Returned;

        public ReturnEmployeeStrategy(IEmployeeRepository employeeRepository, IContractRepository contractRepository)
        {
            _employeeRepository = employeeRepository;
            _contractRepository = contractRepository;
        }

        public void Execute(Employee employee, DateTime contractStartDate)
        {
            var returningEmployee = _employeeRepository.ReturnEmployee(employee);
            _contractRepository.StartContract(returningEmployee.Id, contractStartDate);
        }
    }
}
