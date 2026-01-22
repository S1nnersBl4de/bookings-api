using Bookings.Data;
using Bookings.DTOs.Admin;
using Bookings.Entities;
using Bookings.Enums;
using Bookings.Services.Abstractions;
using Microsoft.EntityFrameworkCore;
using System;


namespace Bookings.Services.Implementations;

public class AdminService : IAdminService
{
    private readonly BookingContext _context;

    public AdminService(BookingContext context)
    {
        _context = context;
    }


    public async Task<List<AdminBookingResponseDto>> GetAllBookingsAsync()
    {
       return await _context.Bookings
            .Include(b => b.User)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => MapToDto(b))
            .ToListAsync();
    }

    public async Task<List<AdminBookingResponseDto>> GetBookingsByUserAsync(Guid userId)
    {
        return await _context.Bookings
            .Include(b => b.User)
            .Where(b => b.UserId == userId)
            .Select(b => MapToDto(b))
            .ToListAsync();
    }


    public async Task ApproveAsync(Guid bookingId)
    {
        var booking = await GetBookingOrThrow(bookingId);
        booking.Status = BookingStatus.Approved;
        await _context.SaveChangesAsync();
    }

    public async Task RejectAsync(Guid bookingId)
    {
        var booking = await GetBookingOrThrow(bookingId);
        booking.Status = BookingStatus.Rejected;
        await _context.SaveChangesAsync();
    }


    public async Task CancelAsync(Guid bookingId)
    {
        var booking = await GetBookingOrThrow(bookingId);
        booking.Status = BookingStatus.Cancelled;
        await _context.SaveChangesAsync();
    }


    //HELPERSSSS 

    private async Task<Booking> GetBookingOrThrow(Guid id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
            throw new Exception("Booking not found.");
        return booking;
    }


    private static AdminBookingResponseDto MapToDto(Booking b)
    {
        return new AdminBookingResponseDto
        {
            Id = b.Id,
            UserId = b.UserId,
            UserEmail = b.User.Email!,
            StartTime = b.StartTime,
            EndTime = b.EndTime,
            Title = b.Title,
            Description = b.Description,
            Status = b.Status.ToString(),
            CreatedAt = b.CreatedAt
        };
    }
}
