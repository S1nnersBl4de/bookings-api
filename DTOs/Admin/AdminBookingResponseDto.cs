namespace Bookings.DTOs.Admin;

public class AdminBookingResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserEmail { get; set;} = null!;

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public string Title { get; set; } = null!;  //Status is string for frontend friendliness
    public string? Description { get; set; }

    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
