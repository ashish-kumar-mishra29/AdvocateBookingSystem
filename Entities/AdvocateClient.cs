namespace AdvocateBooking.Entities
{
    public class AdvocateClient
    {
        public int AdvocateClientId { get; set; }
        public int AdvocateId { get; set; }
        public int ClientUserId { get; set; }
        public int BookingId { get; set; }
        public DateTime AssignedAt { get; set; }

        public Advocate Advocate { get; set; } = null!;
        public User ClientUser { get; set; } = null!;
        public Booking Booking { get; set; } = null!;
    }
}
