using FluentAssertions;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions.Contracts;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using SomeCompany.Interview.EmployeeService.Persistence.Repositories;
using System;
using System.Linq;
using Xunit;

namespace SomeCompany.Interview.EmployeeService.Persistence.Tests.Repositories
{
    public class ContractRepositoryTests
    {
        private ImaginaryDataContext Context => new();

        [Fact(DisplayName = "Starts contract")]
        public void StartsContract()
        {
            var context = Context;
            var repository = new ContractRepository(context);
            var employeeId = 1;
            var contractStartDate = DateTime.Now;

            repository.StartContract(employeeId, contractStartDate);

            context.Contracts.Should().HaveCount(1);
            context.Contracts.First().Id.Should().Be(employeeId);
            context.Contracts.First().StartDate.Should().Be(contractStartDate);
        }

        [Fact(DisplayName = "Starts contract generates new ID")]
        public void StartsContractWithIncrementalId()
        {
            var context = Context;
            var repository = new ContractRepository(context);
            var employeeId = 1;
            var contractStartDate = DateTime.Now;
            context.Contracts.Add(new Contract
            {
                Id = 1,
                EmployeeId = employeeId,
                StartDate = contractStartDate.AddDays(-1),
                EndDate = contractStartDate.AddHours(-6)
            });

            repository.StartContract(employeeId, contractStartDate);

            context.Contracts.Should().HaveCount(2);
            context.Contracts[1].Id.Should().Be(2);
        }

        [Fact(DisplayName = "Fails starting contract: Active contract exists")]
        public void FailsStartingContract_ActiveContractExists()
        {
            var context = Context;
            var repository = new ContractRepository(context);
            var employeeId = 1;
            var contractStartDate = DateTime.Now;
            context.Contracts.Add(new Contract
            {
                Id = 1,
                EmployeeId = employeeId,
                StartDate = contractStartDate.AddDays(-1),
            });

            Assert.Throws<ContractExistsException>(() => repository.StartContract(employeeId, contractStartDate));

            context.Contracts.Should().HaveCount(1);
            context.Contracts.First().Id.Should().Be(employeeId);
            context.Contracts.First().StartDate.Should().NotBe(contractStartDate);
        }

        [Fact(DisplayName = "Ends contract")]
        public void EndsContract()
        {
            var context = Context;
            var repository = new ContractRepository(context);
            var employeeId = 1;
            var contractEndDate = DateTime.Now;
            context.Contracts.Add(new Contract
            {
                Id = 1,
                EmployeeId = employeeId,
                StartDate = contractEndDate.AddDays(-1),
            });

            repository.EndContract(employeeId, contractEndDate);

            context.Contracts.Should().HaveCount(1);
            context.Contracts.First().Id.Should().Be(employeeId);
            context.Contracts.First().StartDate.Should().Be(contractEndDate.AddDays(-1));
            context.Contracts.First().EndDate.Should().Be(contractEndDate);
        }

        [Fact(DisplayName = "End contract bypass: contract not found")]
        public void EndsContractBypass_ContractNotFound()
        {
            var context = Context;
            var repository = new ContractRepository(context);
            var employeeId = 1;
            var contractEndDate = DateTime.Now;

            repository.EndContract(employeeId, contractEndDate);

            context.Contracts.Should().BeEmpty();
        }

        [Fact(DisplayName = "Gets employee contract")]
        public void GetsEmployeeContract()
        {
            var context = Context;
            var repository = new ContractRepository(context);
            var employeeId = 1;
            context.Contracts.Add(new Contract
            {
                Id = 1,
                EmployeeId = employeeId,
                StartDate = DateTime.Now,
            });

            var result = repository.GetEmployeeContract(employeeId);

            result.Should().NotBeNull();
            result.EmployeeId.Should().Be(employeeId);
            result.Id.Should().Be(1);
        }
    }
}
