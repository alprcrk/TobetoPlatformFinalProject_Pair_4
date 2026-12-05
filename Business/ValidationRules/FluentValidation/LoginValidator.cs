using Business.Dtos.Auth.Requests;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.ValidationRules.FluentValidation
{
    public class LoginValidator : AbstractValidator<UserLoginRequest>
    {
        public LoginValidator()
        {
            RuleFor(l => l.Email).NotEmpty().WithMessage("E-posta boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.");
            RuleFor(l => l.Password).NotEmpty().WithMessage("Şifre boş bırakılamaz.");
        }
    }
}
