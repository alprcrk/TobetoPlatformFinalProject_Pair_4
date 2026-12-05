using Business.Dtos.Auth.Requests;
using Business.Rules;
using FluentValidation;

namespace Business.ValidationRules.FluentValidation
{
    public class RegisterValidator : AbstractValidator<UserRegisterRequest>
    {
        public RegisterValidator()
        {
            RuleFor(p => p.FirstName).NotEmpty().WithMessage("Ad boş bırakılamaz.")
                .MaximumLength(50).WithMessage("Ad en fazla 50 karakter olabilir.");
            RuleFor(p => p.LastName).NotEmpty().WithMessage("Soyad boş bırakılamaz.")
                .MaximumLength(50).WithMessage("Soyad en fazla 50 karakter olabilir.");
            RuleFor(p => p.Email).NotEmpty().WithMessage("E-posta boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.");
            RuleFor(p => p.Password).Must(PasswordPolicy.IsValid).WithMessage(PasswordPolicy.Description);
        }
    }
}
