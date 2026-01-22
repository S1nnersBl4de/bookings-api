using Bookings.DTOs.Bookings;

namespace Bookings.Services.Abstractions;

public interface IBookingService
{
    Task CreateAsync(Guid userId, CreateBookingDto dto);
    Task<List<BookingResponseDto>> GetMyBookingsAsync(Guid userId);
    Task CancelAsync(Guid userId, Guid bookingId);
}
