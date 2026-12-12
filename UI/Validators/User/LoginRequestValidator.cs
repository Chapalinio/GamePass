using FluentValidation;
using UI.Contracts.User;

namespace UI.Validators.User
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(u => u.Login)
                .NotEmpty().WithMessage("Login is required");

            RuleFor(u => u.Password)
                .NotEmpty().WithMessage("Password is required");
        }
    }
}
