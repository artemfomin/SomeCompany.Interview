using FluentValidation;

namespace SomeCompany.Interview.EmployeeService.Application.UseCases.RemoveEmployee
{
    internal class RemoveEmployeeCommandValidator : AbstractValidator<RemoveEmployeeCommand>
    {
        public RemoveEmployeeCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                    .WithMessage("Trying to fire an invisible man? If not ID shouldn't be empty");

            RuleFor(x => x.ContractEndDate)
                .Must(x => x.Date >= DateTime.Now.Date)
                    .WithMessage("You can't fire this person in the past");
        }
    }
}
