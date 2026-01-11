namespace AdvocateBooking.Entities
{
    public class Policy
    {
        public int PolicyId { get; set; }
        public string PolicyName { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<RolePolicy> RolePolicies { get; set; } = new List<RolePolicy>();
    }
}
