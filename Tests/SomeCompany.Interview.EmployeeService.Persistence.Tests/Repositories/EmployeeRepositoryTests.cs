using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions.Employees;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using SomeCompany.Interview.EmployeeService.Persistence.Repositories;
using System.Linq;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Persistence.Tests.Repositories
{
    public class EmployeeRepositoryTests
    {
        private ImaginaryDataContext Context => new();

        [Fact(DisplayName = "Adds employee")]
        public void AddsEmployee()
        {
            var context = Context;
            var repository = new EmployeeRepository(context);
            var employee = new Employee
            {
                Id = 1,
                FullName = "Joe First",
                HourlySalary = 100
            };

            repository.AddEmployee(employee);

            context.ActiveEmployees.Should().HaveCount(1);
            context.ActiveEmployees.First().Id.Should().Be(employee.Id);
            context.ActiveEmployees.First().FullName.Should().Be(employee.FullName);
            context.ActiveEmployees.First().HourlySalary.Should().Be(employee.HourlySalary);
        }

        [Fact(DisplayName = "Adds employee with incremented ID")]
        public void AddsEmployeeWithIncrementedId()
        {
            var context = Context;
            var repository = new EmployeeRepository(context);
            var existingEmployee = new Employee
            {
                Id = 1,
                FullName = "Joe First",
                HourlySalary = 100
            };

            context.ActiveEmployees.Add(existingEmployee);

            var employeeToAdd = new Employee
            {
                FullName = "Joe Second",
                HourlySalary = 120
            };

            var result = repository.AddEmployee(employeeToAdd);

            result.Should().NotBeNull();
            result.Id.Should().Be(2);
        }

        [Fact(DisplayName = "Adds employee fails: employee exists")]
        public void AddsEmployeeFail_EmployeeExists()
        {
            var context = Context;
            var repository = new EmployeeRepository(context);
            var employee = new Employee
            {
                Id = 1,
                FullName = "Joe First",
                HourlySalary = 100
            };
            context.ActiveEmployees.Add(employee);

            Assert.Throws<EmployeeExistsException>(() => repository.AddEmployee(employee));

            context.ActiveEmployees.Should().HaveCount(1);
            context.ActiveEmployees.First().Id.Should().Be(employee.Id);
            context.ActiveEmployees.First().FullName.Should().Be(employee.FullName);
            context.ActiveEmployees.First().HourlySalary.Should().Be(employee.HourlySalary);
        }

        [Fact(DisplayName = "Returns employee")]
        public void ReturnsEmployee()
        {
            var context = Context;
            var repository = new EmployeeRepository(context);
            var archivedEmployee = new Employee
            {
                Id = 1,
                FullName = "Joe First",
                HourlySalary = 100
            };
            context.ArchivedEmployees.Add(archivedEmployee);

            var employeeToReturn = new Employee
            {
                FullName = archivedEmployee.FullName,
                HourlySalary = 300
            };

            var result = repository.ReturnEmployee(employeeToReturn);

            context.ActiveEmployees.Should().HaveCount(1);
            context.ArchivedEmployees.Should().BeEmpty();
            context.ActiveEmployees.First().Id.Should().Be(archivedEmployee.Id);
            context.ActiveEmployees.First().FullName.Should().Be(archivedEmployee.FullName);
            context.ActiveEmployees.First().HourlySalary.Should().Be(employeeToReturn.HourlySalary);
            result.Id.Should().Be(archivedEmployee.Id);
            result.FullName.Should().Be(archivedEmployee.FullName);
            result.HourlySalary.Should().Be(employeeToReturn.HourlySalary);
        }

        [Fact(DisplayName = "Removes employee")]
        public void RemovesEmployee()
        {
            var context = Context;
            var repository = new EmployeeRepository(context);
            var activeEmployee = new Employee
            {
                Id = 1,
                FullName = "Joe First",
                HourlySalary = 100
            };
            context.ActiveEmployees.Add(activeEmployee);

            repository.RemoveEmployee(activeEmployee.Id);

            context.ArchivedEmployees.Should().HaveCount(1);
            context.ActiveEmployees.Should().BeEmpty();
            context.ArchivedEmployees.First().Id.Should().Be(activeEmployee.Id);
            context.ArchivedEmployees.First().FullName.Should().Be(activeEmployee.FullName);
            context.ArchivedEmployees.First().HourlySalary.Should().Be(activeEmployee.HourlySalary);
        }

        [Fact(DisplayName = "Gets employee")]
        public void GetsEmployee()
        {
            var context = Context;
            var repository = new EmployeeRepository(context);
            var employee = new Employee
            {
                Id = 1,
                FullName = "Joe First",
                HourlySalary = 100
            };
            context.ActiveEmployees.Add(employee);

            var result = repository.GetEmployee(employee.Id);

            result.Should().NotBeNull();
            result?.Id.Should().Be(employee.Id);
            result?.FullName.Should().Be(employee.FullName);
            result?.HourlySalary.Should().Be(employee.HourlySalary);
        }

        [Fact(DisplayName = "Gets employees")]
        public void GetsEmployees()
        {
            var context = Context;
            var repository = new EmployeeRepository(context);
            var employee = new Employee
            {
                Id = 1,
                FullName = "Joe First",
                HourlySalary = 100
            };
            context.ActiveEmployees.Add(employee);

            var result = repository.GetEmployees();

            result.Should().NotBeNull();
            result?.Should().NotBeEmpty();
            result?.First().Id.Should().Be(employee.Id);
            result?.First().FullName.Should().Be(employee.FullName);
            result?.First().HourlySalary.Should().Be(employee.HourlySalary);
        }

        [Fact(DisplayName = "Checks if employee exists")]
        public void ChecksIfEmployeeExists()
        {
            var context = Context;
            var repository = new EmployeeRepository(context);
            var employee = new Employee
            {
                Id = 1,
                FullName = "Joe First",
                HourlySalary = 100
            };
            context.ActiveEmployees.Add(employee);

            var result = repository.Exists(employee);

            result.Should().BeTrue();
        }

        [Fact(DisplayName = "Checks if worked before")]
        public void ChecksIfWorkedBefore()
        {
            var context = Context;
            var repository = new EmployeeRepository(context);
            var employee = new Employee
            {
                Id = 1,
                FullName = "Joe First",
                HourlySalary = 100
            };
            context.ArchivedEmployees.Add(employee);

            var result = repository.HasWorkedBefore(employee);

            result.Should().BeTrue();
        }
    }
}
