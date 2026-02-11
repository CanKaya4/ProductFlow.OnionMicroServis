using Auth.Application.Features.Commands.Register;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Application.Features.Validators.Register
{
    public class RegisterValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.Email).EmailAddress().NotEmpty().WithMessage("Email Boş Geçilemez!");
            RuleFor(x => x.Password).MinimumLength(6).NotEmpty().WithMessage("Password Boş Geçilemez!!");
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(100).WithMessage("İsim 100 karakterden fazla olamaz!");
        }
    }
}
