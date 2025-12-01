using FluentValidation;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.AddEmployee
{
    internal class AddEmployeeCommandValidator : AbstractValidator<AddEmployeeCommand>
    {
        public AddEmployeeCommandValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                    .WithMessage("New employee should have a name. Or should we call him(her) just Joe?");

            RuleFor(x => x.ContractStartDate)
                .Must(x => x.Date >= DateTime.Now.Date)
                    .WithMessage("Employed him yesterday and forgot to put in the system? Sending email to your boss");

            RuleFor(x => x.HourlySalary)
                .Must(x => x > 0)
                    .WithMessage("You don't want this person to work for free, don't you?");
        }
    }
}
