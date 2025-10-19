using System.Net;
namespace HotelBooking.Domain.Exceptions;

public  class BadRequestException : ExceptionBase
{
    public BadRequestException(IEnumerable<string>errors) : base("Validation failed",HttpStatusCode.BadRequest,errors)
    {
        
    }
    
}