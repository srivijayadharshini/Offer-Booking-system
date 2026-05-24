using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfferBookingAPI.Data;
using OfferBookingAPI.Models;

namespace OfferBookingAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BusinessController : ControllerBase
{
    private readonly AppDbContext _context;

    public BusinessController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetBusinesses()
    {
        var businesses =
            _context.Businesses.ToList();

        return Ok(businesses);
    }

    [HttpGet("{id}")]
    public IActionResult GetBusinessById(int id)
    {
        var business =
            _context.Businesses
            .FirstOrDefault(x => x.Id == id);

        if (business == null)
        {
            return NotFound(new
            {
                message = "Business not found"
            });
        }

        return Ok(business);
    }

    [HttpPost]
    public IActionResult AddBusiness(
        Business business)
    {
        if (business == null)
        {
            return BadRequest(new
            {
                message =
                "Business data is required"
            });
        }

        if (string.IsNullOrWhiteSpace(
            business.Name))
        {
            return BadRequest(new
            {
                message =
                "Business name is required"
            });
        }

        _context.Businesses.Add(
            business);

        _context.SaveChanges();

        return Ok(new
        {
            message =
            "Business added successfully",

            business
        });
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteBusiness(
        int id)
    {
        var business =
            _context.Businesses
            .FirstOrDefault(
                x => x.Id == id);

        if (business == null)
        {
            return NotFound(new
            {
                message =
                "Business not found"
            });
        }

        _context.Businesses.Remove(
            business);

        _context.SaveChanges();

        return Ok(new
        {
            message =
            "Business deleted successfully"
        });
    }
}