namespace AdvocateBooking.Entities
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int ClientUserId { get; set; }
        public int AdvocateUserId { get; set; }
        public DateTime BookingDate { get; set; }
        public string TimeSlot { get; set; } = null!;
        public string Status { get; set; } = "Pending";
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }

        public User ClientUser { get; set; } = null!;
        public User AdvocateUser { get; set; } = null!;
    }
}
