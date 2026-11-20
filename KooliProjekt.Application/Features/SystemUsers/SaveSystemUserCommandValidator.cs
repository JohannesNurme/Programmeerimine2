using FluentValidation;

namespace KooliProjekt.Application.Features.SystemUsers;

public class SaveSystemUserCommandValidator : AbstractValidator<SaveSystemUserCommand>
{
    public SaveSystemUserCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.Password).MaximumLength(200);
        RuleFor(x => x.Password).NotEmpty().When(x => x.Id == 0);
    }
}
