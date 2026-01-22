using Bookings.Services.Abstractions;
using Bookings.Entities;
using Bookings.DTOs.Bookings;
using Microsoft.EntityFrameworkCore;
using Bookings.Data;
using Bookings.Enums;

namespace Bookings.Services.Implementations;

public class BookingService : IBookingService
{
    private readonly BookingContext _context;

    public BookingService(BookingContext context)
    {
        _context = context;
    }


    //create bookings
    public async Task CreateAsync(Guid userId, CreateBookingDto dto)
    {
        // Business rule: no past bookings
        if (dto.StartTime <= DateTime.UtcNow)
            throw new Exception("Start time must be in the future.");

        // Business rule: end must be after start
        if (dto.EndTime <= dto.StartTime)
            throw new Exception("End time must be after start time.");

        var hasOverlap = await _context.Bookings.AnyAsync(b =>
        b.Status != BookingStatus.Cancelled &&
        dto.StartTime < b.EndTime &&
        dto.EndTime > b.StartTime
    );

        if (hasOverlap)
            throw new Exception("This time slot is already booked.");


        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Title = dto.Title,
            Description = dto.Description,
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();
    }


    //get bookings by user
    public async Task<List<BookingResponseDto>> GetMyBookingsAsync(Guid userId)
    {
        return await _context.Bookings
            .Where(b => b.UserId == userId)
            .OrderBy(b => b.StartTime)
            .Select(b => new BookingResponseDto
            {
                Id = b.Id,
                StartTime = b.StartTime,
                EndTime = b.EndTime,
                Title = b.Title,
                Description = b.Description,
                Status = b.Status.ToString()
            })
            .ToListAsync();
    } 


    //cancel bookings
    public async Task CancelAsync(Guid userId, Guid bookingId)
    {
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if(booking ==null)
            throw new Exception("Booking not found.");

        //only the owner can cancel
        if(booking.UserId != userId)
            throw new Exception("You are not authorized to cancel this booking.");

        booking.Status = BookingStatus.Cancelled;
        await _context.SaveChangesAsync();
    }
}
