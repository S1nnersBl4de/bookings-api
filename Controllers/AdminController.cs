using Bookings.DTOs.Auth;
using Bookings.Services.Abstractions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace Bookings.Controllers;


[Authorize(Roles ="Admin")]
[Route("api/[controller]")]
[ApiController]
public class AdminController : ControllerBase
{
    private readonly IAdminService _service;

    public AdminController(IAdminService service)
    {
        _service = service;
    }


    [HttpGet("get-all-users-bookings")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllBookingsAsync());
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(Guid userId)
    {
        return Ok(await _service.GetBookingsByUserAsync(userId));
    }

    [HttpPost("{bookingId}/approve")]
    public async Task<IActionResult> Approve(Guid bookingId)
    {
        await _service.ApproveAsync(bookingId);
        return NoContent();
    }

    [HttpPost("{bookingId}/reject")]
    public async Task<IActionResult> Reject(Guid bookingId)
    {
        await _service.RejectAsync(bookingId);
        return NoContent();
    }

    [HttpDelete("{bookingId}/cancel")]
    public async Task<IActionResult> Cancel(Guid bookingId)
    {
        await _service.CancelAsync(bookingId);
        return NoContent();
    }

}
