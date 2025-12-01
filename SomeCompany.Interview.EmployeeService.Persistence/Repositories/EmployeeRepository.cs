using SomeCompany.Interview.EmployeeService.Application.Data;
using SomeCompany.Interview.EmployeeService.Domain.Exceptions.Employees;
using SomeCompany.Interview.EmployeeService.Domain.Models;

namespace SomeCompany.Interview.EmployeeService.Persistence.Repositories
{
    internal class EmployeeRepository : IEmployeeRepository
    {
        private readonly ImaginaryDataContext _context;

        public EmployeeRepository(ImaginaryDataContext context)
        {
            _context = context;
        }

        public Employee AddEmployee(Employee employee)
        {
            if (Exists(employee))
                throw new EmployeeExistsException(employee.FullName);

            employee.Id = GenerateId();
            _context.ActiveEmployees.Add(employee);
            return employee;
        }

        public Employee ReturnEmployee(Employee employee)
        {
            var returningEmployee = _context.ArchivedEmployees.First(x => x.FullName.Equals(employee.FullName));
            _context.ArchivedEmployees.Remove(returningEmployee);
            returningEmployee.HourlySalary = employee.HourlySalary;
            _context.ActiveEmployees.Add(returningEmployee);

            return returningEmployee;
        }

        public Employee? GetEmployee(int id)
        {
            return _context.ActiveEmployees.FirstOrDefault(x => x.Id.Equals(id));
        }

        public Employee[] GetEmployees()
        {
            return _context.ActiveEmployees.ToArray();
        }

        public void RemoveEmployee(int employeeId)
        {
            var leavingEmployee = GetEmployee(employeeId);
            _context.ActiveEmployees.Remove(leavingEmployee);
            _context.ArchivedEmployees.Add(leavingEmployee);
        }

        public bool Exists(Employee employee)
        {
            return Exists(employee.Id) || Exists(employee.FullName);
        }

        public bool Exists(int id)
        {
            return _context.ActiveEmployees.Any(x => x.Id.Equals(id));
        }

        public bool Exists(string fullName)
        {
            return _context.ActiveEmployees.Any(x => x.FullName.Equals(fullName));
        }

        public bool HasWorkedBefore(Employee employee)
        {
            // For testing purposes we assume that employee with the same name has worked before
            // In real life it should be unique ID like passport number or ID card
            return _context.ArchivedEmployees.Any(x => x.FullName.Equals(employee.FullName));
        }

        /// <summary>
        /// Dummy emulation of generated unique incremental ID
        /// </summary>
        /// <returns></returns>
        private int GenerateId()
        {
            if (!_context.ActiveEmployees.Any() && !_context.ArchivedEmployees.Any())
                return 1;

            return _context.ActiveEmployees
                .Union(_context.ArchivedEmployees)
                .Select(x => x.Id)
                .Max() + 1;
        }
    }
}
