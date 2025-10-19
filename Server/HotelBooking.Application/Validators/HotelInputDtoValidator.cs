using FluentValidation;
using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Validators;

public class HotelInputDtoValidator : ValidatorBase<HotelInputDto>
{
    public HotelInputDtoValidator()
    {
        RuleFor(x =>x.Address)
            .NotEmpty()
            .WithMessage("Address is required");
        
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required");
        
        RuleFor(x =>x.Description)
            .NotEmpty()
            .WithMessage("Description is required");
        
    }
    
}