using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfferBookingAPI.Data;
using OfferBookingAPI.Models;

namespace OfferBookingAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BookingController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/booking
    [HttpGet]
    public IActionResult GetBookings()
    {
        var bookings = _context.Bookings
            .Include(x => x.User)
            .Include(x => x.OfferSlot)
            .ToList();

        return Ok(bookings);
    }

    // GET: api/booking/5
    [HttpGet("{id}")]
    public IActionResult GetBookingById(int id)
    {
        var booking = _context.Bookings
            .Include(x => x.User)
            .Include(x => x.OfferSlot)
            .FirstOrDefault(x => x.Id == id);

        if (booking == null)
        {
            return NotFound(new
            {
                message = "Booking not found"
            });
        }

        return Ok(booking);
    }

    // POST: api/booking
    [HttpPost]
    public IActionResult AddBooking(Booking booking)
    {
        if (booking == null)
        {
            return BadRequest(new
            {
                message = "Booking data is required"
            });
        }

        var userExists = _context.Users
            .Any(x => x.Id == booking.UserId);

        if (!userExists)
        {
            return BadRequest(new
            {
                message = "Invalid User"
            });
        }

        var slotExists = _context.OfferSlots
            .Any(x => x.Id == booking.OfferSlotId);

        if (!slotExists)
        {
            return BadRequest(new
            {
                message = "Invalid Offer Slot"
            });
        }

        booking.BookingDate = DateTime.UtcNow;

        _context.Bookings.Add(booking);

        _context.SaveChanges();

        return Ok(new
        {
            message = "Booking added successfully",
            booking
        });
    }

    // DELETE: api/booking/5
    [HttpDelete("{id}")]
    public IActionResult DeleteBooking(int id)
    {
        var booking = _context.Bookings
            .FirstOrDefault(x => x.Id == id);

        if (booking == null)
        {
            return NotFound(new
            {
                message = "Booking not found"
            });
        }

        _context.Bookings.Remove(booking);

        _context.SaveChanges();

        return Ok(new
        {
            message = "Booking deleted successfully"
        });
    }
}