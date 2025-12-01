namespace SomeCompany.Interview.EmployeeService.Domain.Exceptions.Employees
{
    public class EmployeeExistsException : Exception
    {
        public EmployeeExistsException(string employeeName)
            : base($"Employee with name {employeeName} already exists")
        {

        }
    }
}
