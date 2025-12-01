using FluentValidation.Results;
using System;

namespace SomeCompany.Interview.EmployeeService.Domain.Exceptions
{
    public class RequestValidationException : AggregateException
    {
        public short ErrorCode { get; protected set; } = 400;
        public short DetailsCode { get; protected set; } = 1;

        public RequestValidationException()
            : base("One or more validation failures have occurred.")
        {
            Failures = new Dictionary<string, string[]>();
        }

        public RequestValidationException(List<ValidationFailure> failures)
            : this()
        {
            var propertyNames = failures
                .Select(e => e.PropertyName)
                .Distinct();

            foreach (var propertyName in propertyNames)
            {
                var propertyFailures = failures
                    .Where(e => e.PropertyName == propertyName)
                    .Select(e => e.ErrorMessage)
                    .ToArray();

                Failures.Add(propertyName, propertyFailures);
            }
        }

        public IDictionary<string, string[]> Failures { get; }
    }
}
