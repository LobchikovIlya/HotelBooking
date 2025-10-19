using FluentValidation;
using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Validators;

public class RoomInputDtoValidator : ValidatorBase<RoomInputDto>
{
    public RoomInputDtoValidator()
    {
        RuleFor(x =>x.Capacity)
            .GreaterThan(0)
            .WithMessage("Capacity must be greater than 0");
        
        RuleFor(x =>x.PricePerNight)
            .GreaterThan(0)
            .WithMessage("PricePerNight must be greater than 0");
        
        RuleFor(x =>x.HotelId)
            .NotEmpty()
            .WithMessage("HotelId is required");
        
            
        
    }
    
}