namespace AdvocateBooking.Entities
{
    public class RolePolicy
    {
        public int RolePolicyId { get; set; }
        public int RoleId { get; set; }
        public int PolicyId { get; set; }

        public Role Role { get; set; } = null!;
        public Policy Policy { get; set; } = null!;
    }
}
