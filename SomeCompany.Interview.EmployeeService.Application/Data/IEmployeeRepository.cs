using SomeCompany.Interview.EmployeeService.Domain.Models;

namespace SomeCompany.Interview.EmployeeService.Application.Data
{
    public interface IEmployeeRepository
    {
        Employee? GetEmployee(int id);

        Employee[] GetEmployees();

        bool Exists(Employee employee);

        bool Exists(int id);

        bool HasWorkedBefore(Employee employee);

        Employee AddEmployee(Employee employee);

        Employee ReturnEmployee(Employee employee);

        void RemoveEmployee(int employeeId);
    }
}
