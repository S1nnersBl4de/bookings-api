using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Bookings.Entities;

public class User
{
    [Key]
    public Guid Id { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string PasswordHash { get; set; }
    public bool IsEmailConfirmed { get; set; }

    [Required]
    public string Role { get; set; } = "user";
    public DateTime CreatedAt { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

}
