using Bookings.Entities;
using Bookings.DTOs.Admin;

namespace Bookings.Services.Abstractions;

public interface IAdminService
{
    Task<List<AdminBookingResponseDto>> GetAllBookingsAsync();
    Task<List<AdminBookingResponseDto>> GetBookingsByUserAsync(Guid userId);


    Task ApproveAsync(Guid bookingId);
    Task RejectAsync(Guid bookingId);
    Task CancelAsync(Guid bookingId);

}
