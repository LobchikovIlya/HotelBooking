using HotelBooking.Application.Interfaces;
using HotelBooking.Domain.Entities;
using HotelBooking.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly HotelBookingDbContext _context;
   

    public BookingRepository(HotelBookingDbContext context )
    {
        _context = context;
    }

    public async Task<List<Booking>> GetAllAsync()
    {
        return await _context.Bookings
            .Include(b => b.Room)
            .ToListAsync();
    }

    public async  Task<Booking?> GetByIdAsync(Guid id)
    {
        return await _context.Bookings
            .Include(b =>b.Room)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<List<Booking>> GetByUserIdAsync(Guid userId)
    {
        return await _context.Bookings
            .Where(b => b.UserId == userId)
            .Include(b => b.Room)
            .ToListAsync();
        
    }

    public async  Task<Guid> AddAsync(Booking booking)
    {
        await _context.Bookings.AddAsync(booking);
        await _context.SaveChangesAsync();
        return booking.Id;
    }

    public async Task UpdateAsync(Booking booking)
    { 
        _context.Bookings.Update(booking);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Booking booking)
    {
        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();
        
    }

    public async Task<bool> AnyOverlappingAsync(Guid roomId, DateTimeOffset checkIn, DateTimeOffset checkOut)
    {
        return await _context.Bookings
            .AnyAsync(b =>b.Room.Id == roomId &&
                b.CheckIn < checkOut &&
                b.CheckOut > checkIn);
    }
}