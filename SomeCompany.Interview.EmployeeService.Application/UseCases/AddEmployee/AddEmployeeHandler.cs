using AutoMapper;
using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Application.Data.Strategies.AddEmployeeStrategy;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using MediatR;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee
{
    internal class AddEmployeeHandler : IRequestHandler<AddEmployeeCommand, Unit>
    {
        private readonly IEnumerable<IAddEmployeeStrategy> _strategies;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;

        public AddEmployeeHandler(IEnumerable<IAddEmployeeStrategy> strategies, IEmployeeRepository employeeRepository, IMapper mapper)
        {
            _strategies = strategies;
            _employeeRepository = employeeRepository;
            _mapper = mapper;
        }

        public Task<Unit> Handle(AddEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = _mapper.Map<Employee>(request);

            if (_employeeRepository.HasWorkedBefore(employee))
            {
                var returnStrategy = _strategies.First(x => x.Type.Equals(AddEmployeeStrategyType.Returned));
                returnStrategy.Execute(employee, request.ContractStartDate);
            }
            else
            {
                var addNewEmployeeStrategy = _strategies.First(x => x.Type.Equals(AddEmployeeStrategyType.New));
                addNewEmployeeStrategy.Execute(employee, request.ContractStartDate);
            }

            return Task.FromResult(Unit.Value);
        }
    }
}
