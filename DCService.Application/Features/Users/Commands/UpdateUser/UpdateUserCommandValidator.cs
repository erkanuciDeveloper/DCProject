using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DCService.Application.Features.Users.Commands.UpdateUser
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("User id is required.");
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");
            RuleFor(x => x.UserSurname)
                .NotEmpty().WithMessage("Surname is required.")
                .MaximumLength(50).WithMessage("Surname must not exceed 50 characters.");
            RuleFor(x => x.UserEmail)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Email must be a valid email address.")
                .MaximumLength(50).WithMessage("Email must not exceed 50 characters.");
            When(x => !string.IsNullOrWhiteSpace(x.UserPassword), () =>
            {
                RuleFor(x => x.UserPassword!)
                    .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
                    .MaximumLength(50).WithMessage("Password must not exceed 50 characters.")
                    .Matches("(?=.*[a-z])").WithMessage("Password must contain at least one lowercase letter.")
                    .Matches("(?=.*[A-Z])").WithMessage("Password must contain at least one uppercase letter.")
                    .Matches("(?=.*\\d)").WithMessage("Password must contain at least one digit.")
                    .Matches("(?=.*[^A-Za-z0-9])").WithMessage("Password must contain at least one special character.");
            });
        }
    }
}
