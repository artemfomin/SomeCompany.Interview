using System.Diagnostics.CodeAnalysis;

namespace SomeCompany.Interview.EmployeeService.Api.ExceptionHandling.Core
{
    [ExcludeFromCodeCoverage]
    public class ExceptionResult
    {
        public string Type { get; set; }

        public string Message { get; set; }

        public int Code { get; set; }

        public int DetailsCode { get; set; }

        public IDictionary<object, object?> Data { get; set; }
    }
}
