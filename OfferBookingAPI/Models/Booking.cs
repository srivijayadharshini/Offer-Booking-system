namespace OfferBookingAPI.Models
{
    public class Booking
    {
        public int Id { get; set; }

        // Foreign Key -> User
        public int UserId { get; set; }

        // Foreign Key -> OfferSlot
        public int OfferSlotId { get; set; }

        public DateTime BookingDate { get; set; }

        public string Status { get; set; } = "Pending";

        // Navigation Properties
        public User? User { get; set; }

        public OfferSlot? OfferSlot { get; set; }
    }
}