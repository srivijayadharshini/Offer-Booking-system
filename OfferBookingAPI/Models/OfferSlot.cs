namespace OfferBookingAPI.Models;

public class OfferSlot
{
    public int Id { get; set; }

    public DateTime SlotTime { get; set; }

    public bool IsBooked { get; set; }

    public int OfferId { get; set; }

    public Offer? Offer { get; set; }
}