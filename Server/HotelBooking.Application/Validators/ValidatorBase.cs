using FluentValidation;
using HotelBooking.Domain.Exceptions;

namespace HotelBooking.Application.Validators;

public abstract class ValidatorBase<T> : AbstractValidator<T>
{
    public void  ValidateAndThrow(T input)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }
        
        var result = Validate(input);
        if (!result.IsValid)
        {
            throw new BadRequestException(result.Errors.Select(e => e.ErrorMessage).ToArray());
        }
    }
    
}