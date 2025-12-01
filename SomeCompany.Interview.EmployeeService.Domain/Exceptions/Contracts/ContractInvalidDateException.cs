namespace SomeCompany.Interview.EmployeeService.Domain.Exceptions.Contracts
{
    public class ContractInvalidDateException : Exception
    {
        public ContractInvalidDateException(DateTime date, int employeeId, string message)
            : base(message)
        {
            Data.Add("DateProvided", date);
            Data.Add("DateNow", DateTime.Now.Date);
            Data.Add("EmployeeId", employeeId);
        }
    }
}
