using FluentValidation;
using HotelBooking.Domain.Exceptions;
using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Validators;

public class BookingInputDtoValidator : ValidatorBase<BookingInputDto>
{
    public BookingInputDtoValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("UserId is required");
        
        RuleFor(x => x.RoomId)
            .NotEmpty()
            .WithMessage("RoomId is required");
        
        RuleFor(x => x.CheckIn)
            .Must(d => d >= DateTimeOffset.UtcNow.Date)
            .WithMessage("Check-in time is required");
        RuleFor(x => x.CheckOut)
            .GreaterThan(x => x.CheckIn)
            .WithMessage("Check-out time is required");
    }

   
}