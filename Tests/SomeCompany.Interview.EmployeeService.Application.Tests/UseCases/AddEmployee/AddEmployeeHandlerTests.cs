using AutoMapper;
using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Application.Data.Strategies.AddEmployeeStrategy;
using SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Application.Tests.UseCases.AddEmployee
{
    public class AddEmployeeHandlerTests
    {
        private readonly Mock<IAddEmployeeStrategy> _addStrategyMock = new(MockBehavior.Strict);
        private readonly Mock<IAddEmployeeStrategy> _returnStrategyMock = new(MockBehavior.Strict);

        private readonly Mock<IEmployeeRepository> _employeeRepositoryMock = new(MockBehavior.Strict);
        private readonly Mock<IMapper> _mapperMock = new(MockBehavior.Strict);

        private readonly AddEmployeeHandler _handler;

        public AddEmployeeHandlerTests()
        {
            _addStrategyMock.SetupGet(x => x.Type)
                .Returns(AddEmployeeStrategyType.New);
            _returnStrategyMock.SetupGet(x => x.Type)
                .Returns(AddEmployeeStrategyType.Returned);

            var strategies = new List<IAddEmployeeStrategy>
            {
                _addStrategyMock.Object, _returnStrategyMock.Object
            };

            _handler = new(strategies, _employeeRepositoryMock.Object, _mapperMock.Object);
        }

        [Fact(DisplayName = "Handles request for adding employee")]
        public async Task HandlesAddEmployeeRequest()
        {
            var request = new AddEmployeeCommand
            {
                FullName = "Joe First",
                ContractStartDate = DateTime.Now,
                HourlySalary = 100
            };

            var employee = new Employee
            {
                FullName = request.FullName,
                HourlySalary = request.HourlySalary
            };

            _mapperMock.Setup(x => x.Map<Employee>(request))
                .Returns(employee);
            _employeeRepositoryMock.Setup(x => x.HasWorkedBefore(employee))
                .Returns(false);
            _addStrategyMock.Setup(x => x.Execute(employee, request.ContractStartDate));

            await _handler.Handle(request, CancellationToken.None);

            _mapperMock.Verify(x => x.Map<Employee>(request), Times.Once());
            _employeeRepositoryMock.Verify(x => x.HasWorkedBefore(employee), Times.Once());
            _addStrategyMock.Verify(x => x.Execute(employee, request.ContractStartDate), Times.Once());
        }

        [Fact(DisplayName = "Handles request for returning employee")]
        public async Task HandlesReturnRequest()
        {
            var request = new AddEmployeeCommand
            {
                FullName = "Joe First",
                ContractStartDate = DateTime.Now,
                HourlySalary = 100
            };

            var employee = new Employee
            {
                FullName = request.FullName,
                HourlySalary = request.HourlySalary
            };

            _mapperMock.Setup(x => x.Map<Employee>(request))
                .Returns(employee);
            _employeeRepositoryMock.Setup(x => x.HasWorkedBefore(employee))
                .Returns(true);
            _returnStrategyMock.Setup(x => x.Execute(employee, request.ContractStartDate));

            await _handler.Handle(request, CancellationToken.None);

            _mapperMock.Verify(x => x.Map<Employee>(request), Times.Once());
            _employeeRepositoryMock.Verify(x => x.HasWorkedBefore(employee), Times.Once());
            _returnStrategyMock.Verify(x => x.Execute(employee, request.ContractStartDate), Times.Once());
        }
    }
}
