using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions;
using SomeCompany.Interview.EmployeeService.Domain.Models;
using MediatR;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours
{
    internal class ReportHoursHandler : IRequestHandler<ReportHoursCommand, Unit>
    {
        private IEmployeeMonthlyReportsRepository ReportsRepository { get; init; }

        private IEmployeeRepository EmployeeRepository { get; init; }

        public ReportHoursHandler(IEmployeeMonthlyReportsRepository reportsRepository, IEmployeeRepository employeeRepository)
        {
            ReportsRepository = reportsRepository;
            EmployeeRepository = employeeRepository;
        }

        public async Task<Unit> Handle(ReportHoursCommand request, CancellationToken cancellationToken)
        {
            ValidateEmployeeExists(request.EmployeeId);
            ReportsRepository.ReportHours(request.EmployeeId, request.Date, request.Hours, request.Minutes);

            return Unit.Value;
        }

        private bool ValidateEmployeeExists(int id)
        {
            if (!EmployeeRepository.Exists(id))
                throw new NotFoundException<Employee>($"Employee with ID {id} doesn't exist");

            return true;
        }
    }
}
