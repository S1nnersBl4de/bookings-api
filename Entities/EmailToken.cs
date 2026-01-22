using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookings.Entities;

public class EmailToken
{
    [Key]
    public Guid Id { get; set; }
    [Required]
    public Guid UserId { get; set; }
    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;
    [Required]
    public string Token { get; set; } = null!;
    [Required]
    public string Type { get; set; } = null!; // VerifyEmail / ResetPassword

    public DateTime ExpirationDate { get; set; }

}
