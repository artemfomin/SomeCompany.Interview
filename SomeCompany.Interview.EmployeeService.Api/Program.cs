using SomeCompany.Interview.EmployeeService.Api.Configuration;
using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Api
{
    [ExcludeFromCodeCoverage]
    public class Program
    {
        public static void Main(params string[] args)
        {
            var app = WebApplication.CreateBuilder(args)
                .ConfigureServices()
                .Build()
                .Configure();

            app.Run();
        }
    }
}


