using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Bookings.DTOs.Bookings;
using Bookings.Services.Abstractions;
using Microsoft.AspNetCore.Authorization; //important
using System.Security.Claims;

namespace Bookings.Controllers
{
    [Authorize] //only authorized users can access the endpoints in this controller
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }


        // CREATE BOOKING
        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingDto dto)
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            await _bookingService.CreateAsync(userId, dto);
            return Ok("Booking created successfully.");
        }

        // GET MY BOOKINGS
        [HttpGet("my-bookings")]
        public async Task<IActionResult> GetMyBookings()
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var bookings = await _bookingService.GetMyBookingsAsync(userId);
            return Ok(bookings);
        }

        // CANCEL BOOKING
        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            await _bookingService.CancelAsync(userId, id);
            return Ok("Booking cancelled successfully.");
        }
    }
}
