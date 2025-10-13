using HotelBooking.Application.Interfaces;
using HotelBooking.Domain.Entities;
using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;

    public BookingService(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }


    public async Task<List<BookingDto>> GetAllAsync()
    {
        var bookings = await _bookingRepository.GetAllAsync();
        var bokkingDto = bookings
            .Select(b => new BookingDto
            {
                Id = b.Id,
                UserId = b.UserId,
                RoomId = b.RoomId,
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                
                RoomPrice = b.Room?.PricePerNight ?? 0,
                RoomCapacity = b.Room?.Capacity ?? 0,

            }).ToList();
        
        return bokkingDto;

    }

    public async Task<List<BookingDto>> GetUserBookingAsync(Guid userId)
    {
        var bookings = await _bookingRepository.GetAllAsync();
        var userBooking = bookings
            .Where(u => u.UserId == userId)
            .Select(b => new BookingDto
            {
                Id = b.Id,
                RoomId = b.RoomId,
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                RoomPrice = b.Room?.PricePerNight ?? 0 ,
                RoomCapacity = b.Room?.Capacity ?? 0,
            }).ToList();
        
        return userBooking;

    }

    public async Task<BookingDto?> GetByIdAsync(Guid id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);
        if (booking == null)
        {
            return null;
        }
        var bookingDto = new BookingDto
        {
            Id = booking.Id,
            UserId = booking.UserId,
            RoomId = booking.RoomId,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            RoomPrice = booking.Room?.PricePerNight ?? 0,
            RoomCapacity = booking.Room?.Capacity ?? 0,

        };
        return bookingDto;

    }

    public async Task<Guid> CreateAsync(BookingInputDto booking)
    {
        var overlap = await _bookingRepository.AnyOverlappingAsync(booking.RoomId, booking.CheckIn, booking.CheckOut);
        if (overlap)
        {
            throw new InvalidOperationException("Room is not available for these dates");
        }
        
        var createBokking = new Booking
        {
            UserId = booking.UserId,
            RoomId = booking.RoomId,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,

        };
            var id = await  _bookingRepository.AddAsync(createBokking); 
       
       return id;
    }

    public async  Task UpdateAsync(Guid id,BookingInputDto booking)
    {
        var existingBooking = await _bookingRepository.GetByIdAsync(id);
        if (existingBooking == null)
        {
            throw new InvalidOperationException("Booking not found");
        }
        var overlap = await _bookingRepository.AnyOverlappingAsync(booking.RoomId, booking.CheckIn, booking.CheckOut);
        if (overlap)
        {
            throw new InvalidOperationException("Room is not available for these dates");
        }
       existingBooking.CheckIn = booking.CheckIn;
       existingBooking.CheckOut = booking.CheckOut;
       existingBooking.RoomId = booking.RoomId;
       existingBooking.UserId = booking.UserId;
       
       await _bookingRepository.UpdateAsync(existingBooking);
    }

    public async Task DeleteAsync(Guid id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);
        if (booking == null)
        {
            throw new InvalidOperationException("Booking not found");
        }
        await _bookingRepository.DeleteAsync(booking);
        
    }

    
}