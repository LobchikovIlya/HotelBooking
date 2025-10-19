using FluentValidation;
using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Validators;

public class CityInputDtoValidator : ValidatorBase<CityInputDto>
{
    public CityInputDtoValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("City name must be between 3 and 50 characters");
    }

}
