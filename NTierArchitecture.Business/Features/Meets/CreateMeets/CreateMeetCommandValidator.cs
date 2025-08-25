
using FluentValidation;

namespace NTierArchitecture.Business.Features.Meets.CreateMeets;


public class CreateMeetCommandValidator : AbstractValidator<CreateMeetCommand>
{
    public CreateMeetCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Etkinlik adı boş olamaz.")
            .MaximumLength(100).WithMessage("Etkinlik adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.FileUrl)
            .NotEmpty().WithMessage("Dosya URL'si belirtilmelidir.")
            .Must(url => Uri.IsWellFormedUriString(url, UriKind.Absolute))
            .WithMessage("Geçerli bir URL girilmelidir.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Açıklama boş olamaz.")
            .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");

        RuleFor(x => x.StartTime)
            .GreaterThan(DateTime.UtcNow).WithMessage("Başlangıç zamanı gelecekte olmalıdır.");

        RuleFor(x => x.EndTime)
            .GreaterThan(x => x.StartTime).WithMessage("Bitiş zamanı, başlangıç zamanından sonra olmalıdır.");
    }
}
