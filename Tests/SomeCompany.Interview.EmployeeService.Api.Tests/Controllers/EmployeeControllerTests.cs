using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Api.Controllers;
using SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee;
using SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using SomeCompany.Interview.EmployeeService.Sdk;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Api.Tests.Controllers
{
    public class EmployeeControllerTests
    {
        private readonly Mock<ICompanyServiceAdapter> _companyServiceAdapterMock = new(MockBehavior.Strict);

        private readonly EmployeeController _controller;

        public EmployeeControllerTests()
        {
            _controller = new EmployeeController(_companyServiceAdapterMock.Object);
        }

        [Fact(DisplayName = "Gets employees with content")]
        public async Task GetsEmployeesWithContent()
        {
            var employees = new List<Employee>
            {
                new Employee { Id = 1, FullName = "Joe", HourlySalary = 10 },
                new Employee { Id = 2, FullName = "Jack", HourlySalary = 20 },
            };

            _companyServiceAdapterMock.SetupGet(x => x.Employees)
                .Returns(employees.ToArray());

            var execResult = await _controller.GetEmployees();
            var result = execResult.Result as OkObjectResult;
            result.Should().NotBeNull();
            var value = (Employee[])result.Value;

            value.Should().NotBeNull();
            value.Should().HaveCount(2);
            value.First().FullName.Should().Be(employees.First().FullName);
        }

        [Fact(DisplayName = "Gets employees with no content")]
        public async Task GetsEmployeesWithNoContent()
        {
            var employees = new List<Employee>();

            _companyServiceAdapterMock.SetupGet(x => x.Employees)
                .Returns(employees.ToArray());

            var execResult = await _controller.GetEmployees();
            var result = execResult.Result as NoContentResult;
            result.StatusCode.Should().Be((int)HttpStatusCode.NoContent);
        }

        [Fact(DisplayName = "Adds employee")]
        public async Task AddsEmployee()
        {
            var request = new AddEmployeeCommand
            {
                FullName = "Joe First",
                ContractStartDate = DateTime.Now,
                HourlySalary = 120
            };

            _companyServiceAdapterMock.Setup(x => x.AddEmployee(request));

            var execResult = await _controller.AddEmployee(request);

            ((NoContentResult)execResult).StatusCode.Should().Be((int)HttpStatusCode.NoContent);
        }

        [Fact(DisplayName = "Removes employee")]
        public async Task RemovesEmployee()
        {
            var request = new RemoveEmployeeCommand
            {
                Id = 1,
                ContractEndDate = DateTime.Now
            };

            _companyServiceAdapterMock.Setup(x => x.RemoveEmployee(request));

            var execResult = await _controller.DeleteEmployee(request);

            ((NoContentResult)execResult).StatusCode.Should().Be((int)HttpStatusCode.NoContent);
        }
    }
}
