using FluentValidation;
using UI.Contracts.User;

namespace UI.Validators.User
{
    public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
    {
        public RefreshTokenRequestValidator()
        {
            RuleFor(rt => rt.RefreshToken)
                .NotEmpty()
                .WithMessage("Refresh token is required.")
                .Length(64).WithMessage("Refresh token must be 64 characters long.");
        }
    }
}
