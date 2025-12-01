using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions.Contracts;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Application.Tests.UseCases.RemoveEmployee
{
    public class RemoveEmployeeHandlerTests
    {
        private readonly Mock<IEmployeeRepository> _employeeRepositoryMock = new(MockBehavior.Strict);
        private readonly Mock<IContractRepository> _contractRepositoryMock = new(MockBehavior.Strict);

        private readonly RemoveEmployeeHandler _handler;

        public RemoveEmployeeHandlerTests()
        {
            _handler = new(_employeeRepositoryMock.Object, _contractRepositoryMock.Object);
        }

        [Fact(DisplayName = "Handles successfully")]
        public async Task Handles()
        {
            var command = new RemoveEmployeeCommand
            {
                Id = 1,
                ContractEndDate = DateTime.Now
            };

            var contract = new Contract
            {
                Id = 1,
                EmployeeId = command.Id,
                StartDate = DateTime.Now.AddDays(-1),
            };

            _employeeRepositoryMock.Setup(x => x.Exists(command.Id))
                .Returns(true);
            _employeeRepositoryMock.Setup(x => x.RemoveEmployee(command.Id));
            _contractRepositoryMock.Setup(x => x.GetEmployeeContract(command.Id))
                .Returns(contract);
            _contractRepositoryMock.Setup(x => x.EndContract(command.Id, command.ContractEndDate));

            await _handler.Handle(command, CancellationToken.None);

            _employeeRepositoryMock.Verify(x => x.Exists(command.Id), Times.Once());
            _employeeRepositoryMock.Verify(x => x.RemoveEmployee(command.Id), Times.Once());
            _contractRepositoryMock.Verify(x => x.GetEmployeeContract(command.Id), Times.Once());
            _contractRepositoryMock.Verify(x => x.EndContract(command.Id, command.ContractEndDate), Times.Once());
        }

        [Fact(DisplayName = "Handles with error: Employee doesn't exist")]
        public async Task HandlesWithError_EmployeeDoesntExist()
        {
            var command = new RemoveEmployeeCommand
            {
                Id = 1,
                ContractEndDate = DateTime.Now
            };

            var contract = new Contract
            {
                Id = 1,
                EmployeeId = command.Id,
                StartDate = DateTime.Now.AddDays(-1),
            };

            _employeeRepositoryMock.Setup(x => x.Exists(command.Id))
                .Returns(false);

            await Assert.ThrowsAsync<NotFoundException<Employee>>(async () => await _handler.Handle(command, CancellationToken.None));

            _employeeRepositoryMock.Verify(x => x.Exists(command.Id), Times.Once());
            _employeeRepositoryMock.Verify(x => x.RemoveEmployee(command.Id), Times.Never());
            _contractRepositoryMock.Verify(x => x.GetEmployeeContract(command.Id), Times.Never());
            _contractRepositoryMock.Verify(x => x.EndContract(command.Id, command.ContractEndDate), Times.Never());
        }

        [Fact(DisplayName = "Handles with error: contract doesn't exist")]
        public async Task HandlesWithError_ContractDoesntExist()
        {
            var command = new RemoveEmployeeCommand
            {
                Id = 1,
                ContractEndDate = DateTime.Now
            };

            _employeeRepositoryMock.Setup(x => x.Exists(command.Id))
                .Returns(true);
            _employeeRepositoryMock.Setup(x => x.RemoveEmployee(command.Id));
            _contractRepositoryMock.Setup(x => x.GetEmployeeContract(command.Id))
                .Returns((Contract)null);
            _contractRepositoryMock.Setup(x => x.EndContract(command.Id, command.ContractEndDate));

            await Assert.ThrowsAsync<NotFoundException<Contract>>(async () => await _handler.Handle(command, CancellationToken.None));

            _employeeRepositoryMock.Verify(x => x.Exists(command.Id), Times.Once());
            _employeeRepositoryMock.Verify(x => x.RemoveEmployee(command.Id), Times.Never());
            _contractRepositoryMock.Verify(x => x.GetEmployeeContract(command.Id), Times.Once());
            _contractRepositoryMock.Verify(x => x.EndContract(command.Id, command.ContractEndDate), Times.Never());
        }

        [Fact(DisplayName = "Handles with error: Contract closed")]
        public async Task HandlesWithError_ContractClosed()
        {
            var command = new RemoveEmployeeCommand
            {
                Id = 1,
                ContractEndDate = DateTime.Now
            };

            var contract = new Contract
            {
                Id = 1,
                EmployeeId = command.Id,
                StartDate = DateTime.Now.AddDays(-1),
                EndDate = DateTime.Now
            };

            _employeeRepositoryMock.Setup(x => x.Exists(command.Id))
                .Returns(true);
            _employeeRepositoryMock.Setup(x => x.RemoveEmployee(command.Id));
            _contractRepositoryMock.Setup(x => x.GetEmployeeContract(command.Id))
                .Returns(contract);
            _contractRepositoryMock.Setup(x => x.EndContract(command.Id, command.ContractEndDate));


            await Assert.ThrowsAsync<ContractInvalidDateException>(async () => await _handler.Handle(command, CancellationToken.None));

            _employeeRepositoryMock.Verify(x => x.Exists(command.Id), Times.Once());
            _employeeRepositoryMock.Verify(x => x.RemoveEmployee(command.Id), Times.Never());
            _contractRepositoryMock.Verify(x => x.GetEmployeeContract(command.Id), Times.Once());
            _contractRepositoryMock.Verify(x => x.EndContract(command.Id, command.ContractEndDate), Times.Never());
        }

        [Fact(DisplayName = "Handles with error: end date less than start")]
        public async Task HandlesWithError_EndDateLessThanStart()
        {
            var command = new RemoveEmployeeCommand
            {
                Id = 1,
                ContractEndDate = DateTime.Now.AddDays(-2)
            };

            var contract = new Contract
            {
                Id = 1,
                EmployeeId = command.Id,
                StartDate = DateTime.Now.AddDays(-1)
            };

            _employeeRepositoryMock.Setup(x => x.Exists(command.Id))
                .Returns(true);
            _employeeRepositoryMock.Setup(x => x.RemoveEmployee(command.Id));
            _contractRepositoryMock.Setup(x => x.GetEmployeeContract(command.Id))
                .Returns(contract);
            _contractRepositoryMock.Setup(x => x.EndContract(command.Id, command.ContractEndDate));


            await Assert.ThrowsAsync<ContractInvalidDateException>(async () => await _handler.Handle(command, CancellationToken.None));

            _employeeRepositoryMock.Verify(x => x.Exists(command.Id), Times.Once());
            _employeeRepositoryMock.Verify(x => x.RemoveEmployee(command.Id), Times.Never());
            _contractRepositoryMock.Verify(x => x.GetEmployeeContract(command.Id), Times.Once());
            _contractRepositoryMock.Verify(x => x.EndContract(command.Id, command.ContractEndDate), Times.Never());
        }
    }
}
