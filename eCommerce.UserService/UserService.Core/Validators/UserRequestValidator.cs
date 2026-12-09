using FluentValidation;
using UserService.Core.DTO;

namespace UserService.Core.Validators
{
    public class UserRequestValidator : AbstractValidator<UserRequest>
    {
        public UserRequestValidator()
        {
            RuleFor(x => x.Email)
                .Empty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(x => x.Password)
                .Empty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
            RuleFor(x => x.FirstName)
                .Empty().WithMessage("First name is required.");
            RuleFor(x => x.LastName)
                .Empty().WithMessage("Last name is required.");
            RuleFor(x => x.Address1)
                .Empty().WithMessage("Address1 is required.");
        }
    }
}
