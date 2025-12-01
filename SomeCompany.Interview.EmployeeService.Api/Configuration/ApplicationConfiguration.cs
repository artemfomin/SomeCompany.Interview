using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Api.Configuration
{
    [ExcludeFromCodeCoverage]
    internal static class ApplicationConfiguration
    {
        internal static WebApplication Configure(this WebApplication app)
        {
            app.UseSwaggerForDevelopment();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            return app;
        }
    }
}
