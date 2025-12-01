namespace SomeCompany.Interview.EmployeeService.Domain.Exceptions
{
    public class NotFoundException<TModel> : Exception
    {
        public NotFoundException(string message)
            : base($"Model of type {typeof(TModel).Name} not found. {message}")
        {

        }
    }
}
