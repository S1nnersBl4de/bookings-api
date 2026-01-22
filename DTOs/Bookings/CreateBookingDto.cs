namespace Bookings.DTOs.Bookings;

public class CreateBookingDto
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }

}
