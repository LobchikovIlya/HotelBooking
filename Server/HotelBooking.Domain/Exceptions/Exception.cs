using System.Net;

namespace HotelBooking.Domain.Exceptions;

public abstract class ExceptionBase : Exception  
{
    public virtual HttpStatusCode HttpStatusCode { get; }
    public IEnumerable<string> Errors { get; } = Array.Empty<string>();

    protected ExceptionBase(string message, HttpStatusCode httpStatusCode,IEnumerable<string> errors = null) : base(message)
    {
        HttpStatusCode = httpStatusCode;
        if(errors != null)
            Errors = errors;
    }
    
}   