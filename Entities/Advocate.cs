namespace AdvocateBooking.Entities
{
    public class Advocate
    {
        public int AdvocateId { get; set; }
        public int UserId { get; set; }
        public int SpecId { get; set; }
        public int ExperienceYear { get; set; }
        public string About { get; set; } = null!;
        public string State { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Street { get; set; } = null!;
        public decimal Fees { get; set; }
        public decimal Rating { get; set; }
        public DateTime CreatedAt { get; set; }

        public User User { get; set; } = null!;
        public Specialization Spec { get; set; } = null!;
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<AdvocateClient> AdvocateClients { get; set; } = new List<AdvocateClient>();
    }
}
