namespace OfferBookingAPI.Models;

public class Offer
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal DiscountPercentage { get; set; }

    public DateTime ExpiryDate { get; set; }

    public int BusinessId { get; set; }

    public Business? Business { get; set; }
}