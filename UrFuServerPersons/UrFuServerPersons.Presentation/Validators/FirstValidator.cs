using FluentValidation;
using UrFuServerPersons.Presentation.Models;

namespace UrFuServerPersons.Presentation.Validators;

public class FirstValidator : AbstractValidator<PersonRequest>
{
    public FirstValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("My error");
    }
}