using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Application.UseCases.GetEmployees;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using Moq;
using System;
using System.Threading;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Application.Tests.UseCases.GetEmployees
{
    public class GetEmployeesHandlerTests
    {
        private readonly Mock<IEmployeeRepository> _employeeRepositoryMock = new(MockBehavior.Strict);

        private readonly GetEmployeesHandler _handler;

        public GetEmployeesHandlerTests()
        {
            _handler = new(_employeeRepositoryMock.Object);
        }

        [Fact]
        public void Handles()
        {
            var request = new GetEmployeesQuery();

            _employeeRepositoryMock.Setup(x => x.GetEmployees())
                .Returns(Array.Empty<Employee>());

            _handler.Handle(request, CancellationToken.None);

            _employeeRepositoryMock.Verify(x => x.GetEmployees(), Times.Once());
        }
    }
}
