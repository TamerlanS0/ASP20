using FluentValidation;
using Project.DTOs;

namespace Project.Validators;

public class UserValidator : AbstractValidator<RegisterUserDto>
{
    public UserValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        RuleFor(x => x.Name).NotEmpty();
    }
}