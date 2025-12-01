using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Api.Configuration
{
    [ExcludeFromCodeCoverage]
    public static class SwaggerConfiguration
    {
        internal static IServiceCollection AddSwaggerServices(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }

        internal static WebApplication UseSwaggerForDevelopment(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI();

            return app;
        }
    }
}
