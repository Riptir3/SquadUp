using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SquadUp.Models;

namespace SquadUp.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<OutboxMessage> OutboxMessages { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(entity => {
                entity.ToTable(name: "Users");
            });
        }
    }
}
