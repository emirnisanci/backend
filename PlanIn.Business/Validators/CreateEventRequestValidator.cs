using FluentValidation;
using PlanIn.Entities.DTOs.Events;

namespace PlanIn.Business.Validators
{
    /// <summary>
    /// Validator for CreateEventRequest
    /// </summary>
    public class CreateEventRequestValidator : AbstractValidator<CreateEventRequest>
    {
        public CreateEventRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Etkinlik başlığı zorunludur.")
                .MaximumLength(200).WithMessage("Etkinlik başlığı en fazla 200 karakter olabilir.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Etkinlik açıklaması zorunludur.")
                .MaximumLength(2000).WithMessage("Açıklama en fazla 2000 karakter olabilir.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Geçerli bir kategori seçilmelidir.");

            RuleFor(x => x.ThemeId)
                .GreaterThan(0).WithMessage("Geçerli bir tema seçilmelidir.");

            RuleFor(x => x.StartDate)
                .GreaterThan(DateTime.Now).WithMessage("Başlangıç tarihi gelecekte olmalıdır.");

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate).WithMessage("Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");

            RuleFor(x => x.StartTime)
                .NotEmpty().WithMessage("Başlangıç saati zorunludur.")
                .Matches(@"^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$").WithMessage("Geçerli bir saat formatı giriniz (HH:mm).");

            RuleFor(x => x.EndTime)
                .NotEmpty().WithMessage("Bitiş saati zorunludur.")
                .Matches(@"^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$").WithMessage("Geçerli bir saat formatı giriniz (HH:mm).");

            When(x => x.HasLimit, () =>
            {
                RuleFor(x => x.ParticipantLimit)
                    .GreaterThan(0).WithMessage("Katılımcı limiti 0'dan büyük olmalıdır.")
                    .LessThanOrEqualTo(1000).WithMessage("Katılımcı limiti en fazla 1000 olabilir.");
            });

            When(x => x.IsOnline, () =>
            {
                RuleFor(x => x.PlatformId)
                    .GreaterThan(0).WithMessage("Online etkinlikler için platform seçilmelidir.");
                
                RuleFor(x => x.PlatformUrl)
                    .NotEmpty().WithMessage("Online etkinlikler için platform URL'i zorunludur.")
                    .Must(BeAValidUrl).WithMessage("Geçerli bir URL giriniz.");
            });

            When(x => !x.IsOnline, () =>
            {
                RuleFor(x => x.LocationCity)
                    .GreaterThan(0).WithMessage("Fiziksel etkinlikler için şehir seçilmelidir.");

                RuleFor(x => x.LocationCountry)
                    .GreaterThan(0).WithMessage("Fiziksel etkinlikler için ülke seçilmelidir.");

                RuleFor(x => x.LocationAddress)
                    .NotEmpty().WithMessage("Fiziksel etkinlikler için adres zorunludur.");
            });
        }

        private bool BeAValidUrl(string? url)
        {
            if (string.IsNullOrEmpty(url)) return false;
            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
}
