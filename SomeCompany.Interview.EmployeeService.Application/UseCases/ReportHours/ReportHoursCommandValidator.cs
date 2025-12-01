using FluentValidation;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.ReportHours
{
    internal class ReportHoursCommandValidator : AbstractValidator<ReportHoursCommand>
    {
        public ReportHoursCommandValidator()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty()
                    .WithMessage("Do you want to report hours for invisible man?");

            RuleFor(x => x.Date)
                .GreaterThan(DateTime.Now.AddDays(-30))
                    .WithMessage("Let's imagine we can report not further that 30 days back");

            RuleFor(x => x.Hours)
                .NotEmpty()
                .When(x => x.Minutes == 0)
                    .WithMessage("To report time you should report time");

            RuleFor(x => x.Minutes)
                .NotEmpty()
                .When(x => x.Hours == 0)
                    .WithMessage("To report time you should report time");
        }
    }
}
