using AutoMapper;
using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Validators;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Exceptions;
using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly BookingInputDtoValidator _bookingInputDtoValidator;
    private readonly IMapper _mapper;

    public BookingService(IBookingRepository bookingRepository, BookingInputDtoValidator bookingInputDtoValidator,
        IMapper mapper)
    {
        _bookingRepository = bookingRepository;
        _bookingInputDtoValidator = bookingInputDtoValidator;
        _mapper = mapper;
    }


    public async Task<List<BookingDto>> GetAllAsync()
    {
        var bookings = await _bookingRepository.GetAllAsync();
        var bookingsDto = _mapper.Map<List<BookingDto>>(bookings);

        return bookingsDto;
    }

    public async Task<List<BookingDto>> GetUserBookingAsync(Guid userId)
    {
        var bookings = await _bookingRepository.GetByUserIdAsync(userId);
        if (bookings is null) return new List<BookingDto>();
        var userBookingsDto = _mapper.Map<List<BookingDto>>(bookings);

        return userBookingsDto;
    }

    public async Task<BookingDto?> GetByIdAsync(Guid id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);
        if (booking == null)
        {
            return null;
        }

        var bookingDto = _mapper.Map<BookingDto>(booking);
        return bookingDto;
    }

    public async Task<Guid> CreateAsync(BookingInputDto booking)
    {
        _bookingInputDtoValidator.ValidateAndThrow(booking);
        var overlap = await _bookingRepository.AnyOverlappingAsync(booking.RoomId, booking.CheckIn, booking.CheckOut);
        if (overlap)
        {
            throw new BadRequestException(new[] { "Room is not available for these dates" });
        }

        var createdBooking = _mapper.Map<Booking>(booking);
        var id = await _bookingRepository.AddAsync(createdBooking);

        return id;
    }

    public async Task UpdateAsync(Guid id, BookingInputDto booking)
    {
        _bookingInputDtoValidator.ValidateAndThrow(booking);
        var existingBooking = await _bookingRepository.GetByIdAsync(id);
        if (existingBooking == null)
        {
            throw new InvalidOperationException("Booking not found");
        }

        var overlap = await _bookingRepository.AnyOverlappingAsync(booking.RoomId, booking.CheckIn, booking.CheckOut);
        if (overlap)
        {
            throw new BadRequestException(new[] { "Room is not available for these dates" });
        }

        _mapper.Map(booking, existingBooking);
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
