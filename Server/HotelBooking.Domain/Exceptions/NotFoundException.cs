using System.Net;
namespace HotelBooking.Domain.Exceptions;

public class NotFoundException : ExceptionBase
{
    public NotFoundException(string message,IEnumerable<string> errors) : base(message, HttpStatusCode.NotFound, errors)
    {
        
    }
    
}