using SomeCompany.Interview.EmployeeService.Application.MediatR.Types;
using MediatR;

namespace SomeCompany.Interview.EmployeeService.Application.MediatR.Extensions
{
    /// <summary>
    /// Extensions designed for
    /// 1. CQRS compliance
    /// 2. Service extensibility
    /// (e.g. With real database we need to open transaction on commands bypassing queries)
    /// </summary>
    public static class CQRSMediatRExtensions
    {
        public static async Task<TResponse> SendQuery<TResponse>(this IMediator mediator,
            IQuery<TResponse> query,
            CancellationToken cancellationToken = default)
        {
            return await mediator.Send(query, cancellationToken);
        }

        public static async Task<TResponse> SendCommand<TResponse>(this IMediator mediator,
            ICommand<TResponse> command,
            CancellationToken cancellationToken = default)
        {
            return await mediator.Send(command, cancellationToken);
        }
    }
}
