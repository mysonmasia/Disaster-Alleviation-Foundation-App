using DisasterAlleviationFoundationApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DisasterAlleviationFoundationApp.Data
{
    public class DisasterDbContext : DbContext
    {
        public DisasterDbContext(DbContextOptions<DisasterDbContext> options) : base(options)
        {
        } 

        
        public DbSet<User> Users { get; set; }
        
        public DbSet<Donation> Donations { get; set; }
        public DbSet<ReliefProject> ReliefProjects { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }

    }
}
