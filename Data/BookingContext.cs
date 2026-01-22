using Microsoft.EntityFrameworkCore;
using Bookings.Entities;

namespace Bookings.Data;

public class BookingContext : DbContext
{
    public BookingContext(DbContextOptions<BookingContext> options) : base(options)
    {

    }


    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Booking> Bookings { get; set; } = null!;
    public DbSet<EmailToken> EmailTokens { get; set; } = null!;

}
