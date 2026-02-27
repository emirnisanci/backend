using FluentValidation;
using PlanIn.Entities.DTOs.Auth;

namespace PlanIn.Business.Validators
{
    /// <summary>
    /// Validator for RegisterDto
    /// Validates based on IsCommunity flag - either individual or community fields are required
    /// </summary>
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            // Common fields (always required)
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi zorunludur.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.")
                .MaximumLength(100).WithMessage("E-posta adresi en fazla 100 karakter olabilir.");

            RuleFor(x => x.PasswordHash)
                .NotEmpty().WithMessage("Şifre zorunludur.")
                .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.")
                .MaximumLength(100).WithMessage("Şifre en fazla 100 karakter olabilir.");

            // Individual-specific fields (required when IsCommunity = false)
            When(x => !x.IsCommunity, () =>
            {
                RuleFor(x => x.FullName)
                    .NotEmpty().WithMessage("Bireysel kayıt için Ad Soyad zorunludur.")
                    .MaximumLength(100).WithMessage("Ad Soyad en fazla 100 karakter olabilir.");

                RuleFor(x => x.Profession)
                    .MaximumLength(100).WithMessage("Meslek en fazla 100 karakter olabilir.")
                    .When(x => !string.IsNullOrEmpty(x.Profession));

                // Community fields should be ignored/null for individuals - handled in Service layer
                // Rules removed to allow flexible payloads
            });

            // Community-specific fields (required when IsCommunity = true)
            When(x => x.IsCommunity, () =>
            {
                RuleFor(x => x.CommunityName)
                    .NotEmpty().WithMessage("Topluluk kaydı için topluluk adı zorunludur.")
                    .MaximumLength(100).WithMessage("Topluluk adı en fazla 100 karakter olabilir.");

                RuleFor(x => x.CommunityArea)
                    .MaximumLength(100).WithMessage("Topluluk alanı en fazla 100 karakter olabilir.")
                    .When(x => !string.IsNullOrEmpty(x.CommunityArea));

                RuleFor(x => x.CommunityDescription)
                    .MaximumLength(500).WithMessage("Topluluk açıklaması en fazla 500 karakter olabilir.")
                    .When(x => !string.IsNullOrEmpty(x.CommunityDescription));

                // Individual fields should be ignored/null for communities - handled in Service layer
                // Rules removed to allow flexible payloads
            });

            // Optional fields (common validation)
            RuleFor(x => x.Phone)
                .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Geçerli bir telefon numarası giriniz.")
                .When(x => !string.IsNullOrEmpty(x.Phone));

            RuleFor(x => x.InstagramUrl)
                .Must(BeAValidUrl).WithMessage("Geçerli bir Instagram URL'i giriniz.")
                .When(x => !string.IsNullOrEmpty(x.InstagramUrl));

            RuleFor(x => x.FacebookUrl)
                .Must(BeAValidUrl).WithMessage("Geçerli bir Facebook URL'i giriniz.")
                .When(x => !string.IsNullOrEmpty(x.FacebookUrl));

            RuleFor(x => x.LinkedinUrl)
                .Must(BeAValidUrl).WithMessage("Geçerli bir LinkedIn URL'i giriniz.")
                .When(x => !string.IsNullOrEmpty(x.LinkedinUrl));

            RuleFor(x => x.WebsiteUrl)
                .Must(BeAValidUrl).WithMessage("Geçerli bir website URL'i giriniz.")
                .When(x => !string.IsNullOrEmpty(x.WebsiteUrl));
        }

        private bool BeAValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }

    /// <summary>
    /// Validator for LoginDto
    /// </summary>
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi zorunludur.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre zorunludur.");
        }
    }
}
