using EntityLayer.Concrete;
using FluentValidation;
using UI.Dtos.GuestDto;

namespace UI.ValidationRules.GuestValidationRules
{
    public class CreateGuestValidator : AbstractValidator<CreateGuestDto>
    {
        public CreateGuestValidator()
        {
            RuleFor(x=>x.Name).NotEmpty().WithMessage("İsim Alanı Boş Geçilemez").MinimumLength(3).WithMessage("Lütfen En az 3 karakter Giriniz");
            RuleFor(x=>x.Surname).NotEmpty().WithMessage("Soyisim Alanı Boş Geçilemez");
            RuleFor(x=>x.City).NotEmpty().WithMessage("Şehir Alanı Boş Geçilemez");
        }
    }
}