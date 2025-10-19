using System.Net;

namespace HotelBooking.Domain.Exceptions;

public class InternalServerErrorException :ExceptionBase
{
    public InternalServerErrorException(string message,IEnumerable<string>errors) : base(message, HttpStatusCode.InternalServerError, errors)
    {
        
    }
    
}