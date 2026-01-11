using AdvocateBooking.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdvocateBooking.Data
{
    public class AdvocateDbContext : DbContext
    {
        public AdvocateDbContext(DbContextOptions<AdvocateDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Policy> Policies { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RolePolicy> RolePolicies { get; set; }
        public DbSet<Specialization> Specializations { get; set; }
        public DbSet<Advocate> Advocates { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<AdvocateClient> AdvocateClients { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Specialization ----------
            modelBuilder.Entity<Specialization>()
                .HasKey(s => s.SpecId);

            //// UserRole → User (Many-to-One)
            //modelBuilder.Entity<UserRole>()
            //    .HasOne(ur => ur.User)
            //    .WithMany(u => u.UserRoles)
            //    .HasForeignKey(ur => ur.UserId);

            //// UserRole → Role (Many-to-One)
            //modelBuilder.Entity<UserRole>()
            //    .HasOne(ur => ur.Role)
            //    .WithMany(r => r.UserRoles)
            //    .HasForeignKey(ur => ur.RoleId);
        }
    }
}
