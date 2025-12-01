using MediatR;

namespace SomeCompany.Interview.EmployeeService.Application.MediatR.Types
{
    public interface IQuery<T> : IRequest<T>
    {
    }
}
