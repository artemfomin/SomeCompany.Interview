using MediatR;

namespace SomeCompany.Interview.EmployeeService.Application.MediatR.Types
{
    public interface ICommand<TResponse> : IRequest<TResponse>
    {
    }
}
