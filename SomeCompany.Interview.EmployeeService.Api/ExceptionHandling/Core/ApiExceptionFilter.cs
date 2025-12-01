using Microsoft.AspNetCore.Mvc.Filters;

namespace SomeCompany.Interview.EmployeeService.Api.Infrastructure.ExceptionHandling
{
    public class ApiExceptionFilter : IAsyncExceptionFilter
    {
        private readonly IServiceProvider _serviceProvider;

        public ApiExceptionFilter(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task OnExceptionAsync(ExceptionContext context)
        {
            var exception = context.Exception.GetType().Equals(typeof(AggregateException))
                ? ((AggregateException)context.Exception).InnerExceptions.First()
                : context.Exception;

            var strategyType = typeof(IExceptionHandlingStrategy<>).MakeGenericType(exception.GetType());
            var strategy = _serviceProvider.GetService(strategyType) as IExceptionHandlingStrategy;

            if (strategy != null)
            {
                await strategy.ExecuteAsync(context);
            }
            else
            {
                var defaultStrategy = _serviceProvider.GetRequiredService<IExceptionHandlingStrategy<Exception>>();
                await defaultStrategy.ExecuteAsync(context);
            }
        }
    }
}
