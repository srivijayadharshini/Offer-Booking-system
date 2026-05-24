using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfferBookingAPI.Data;
using OfferBookingAPI.Models;

namespace OfferBookingAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OfferController : ControllerBase
{
    private readonly AppDbContext _context;

    public OfferController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/offer
    [HttpGet]
    public IActionResult GetOffers()
    {
        var offers = _context.Offers.ToList();

        return Ok(offers);
    }

    // GET: api/offer/5
    [HttpGet("{id}")]
    public IActionResult GetOfferById(int id)
    {
        var offer = _context.Offers
            .FirstOrDefault(x => x.Id == id);

        if (offer == null)
        {
            return NotFound(new
            {
                message = "Offer not found"
            });
        }

        return Ok(offer);
    }

    // POST: api/offer
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult AddOffer(Offer offer)
    {
        if (offer == null)
        {
            return BadRequest(new
            {
                message = "Offer data is required"
            });
        }

        if (string.IsNullOrWhiteSpace(
            offer.Title))
        {
            return BadRequest(new
            {
                message = "Offer title is required"
            });
        }

        _context.Offers.Add(offer);

        _context.SaveChanges();

        return Ok(new
        {
            message = "Offer added successfully",
            offer
        });
    }

    // DELETE: api/offer/5
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult DeleteOffer(int id)
    {
        var offer = _context.Offers
            .FirstOrDefault(x => x.Id == id);

        if (offer == null)
        {
            return NotFound(new
            {
                message = "Offer not found"
            });
        }

        _context.Offers.Remove(offer);

        _context.SaveChanges();

        return Ok(new
        {
            message =
            "Offer deleted successfully"
        });
    }
}