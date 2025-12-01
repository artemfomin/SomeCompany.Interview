using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Domain.Models;

namespace SomeCompany.Interview.EmployeeService.Application.Data.Strategies.AddEmployeeStrategy
{
    internal class AddNewEmployeeStrategy : IAddEmployeeStrategy
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IContractRepository _contractRepository;

        public AddEmployeeStrategyType Type { get; } = AddEmployeeStrategyType.New;

        public AddNewEmployeeStrategy(IEmployeeRepository employeeRepository, IContractRepository contractRepository)
        {
            _employeeRepository = employeeRepository;
            _contractRepository = contractRepository;
        }

        public void Execute(Employee employee, DateTime contractStartDate)
        {
            var newEmployee = _employeeRepository.AddEmployee(employee);
            _contractRepository.StartContract(newEmployee.Id, contractStartDate);
        }
    }
}
