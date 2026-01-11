namespace AdvocateBooking.Entities
{
    public class Specialization
    {
        public int SpecId { get; set; }
        public string SpecName { get; set; } = null!;
        public string? Description { get; set; }

        public ICollection<Advocate> Advocates { get; set; } = new List<Advocate>();
    }
}
