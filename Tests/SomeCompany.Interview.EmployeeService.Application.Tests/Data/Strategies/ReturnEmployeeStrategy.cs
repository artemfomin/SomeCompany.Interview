using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Application.Data.Strategies.AddEmployeeStrategy;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using Moq;
using System;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Application.Tests.Data.Strategies
{
    public class ReturnEmployeeStrategyTests
    {
        private readonly Mock<IEmployeeRepository> _employeeRepositoryMock = new(MockBehavior.Strict);
        private readonly Mock<IContractRepository> _contractRepositoryMock = new(MockBehavior.Strict);

        private readonly ReturnEmployeeStrategy _strategy;

        public ReturnEmployeeStrategyTests()
        {
            _strategy = new(_employeeRepositoryMock.Object, _contractRepositoryMock.Object);
        }

        [Fact]
        public void Executes()
        {
            var employee = new Employee
            {
                Id = 1,
                FullName = "Joe First",
                HourlySalary = 100
            };

            var contractStartDate = DateTime.Now;

            _employeeRepositoryMock.Setup(x => x.ReturnEmployee(employee))
                .Returns(employee);
            _contractRepositoryMock.Setup(x => x.StartContract(employee.Id, contractStartDate));

            _strategy.Execute(employee, contractStartDate);

            _employeeRepositoryMock.Verify(x => x.ReturnEmployee(employee), Times.Once());
            _contractRepositoryMock.Verify(x => x.StartContract(employee.Id, contractStartDate), Times.Once());
        }
    }
}
