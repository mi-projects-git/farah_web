using FarahProject.Domain.Entity;
using FarahProject.infrastructure.Configutations;
using FarahProject.infrastructure.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace FarahProject.infrastructure.Data.DBContext
{
    public class ApplicationDBContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        //public DbSet<Product> Products { get; set; }
        //public DbSet<Category> Categories { get; set; }
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }
        override protected void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ApplicationUser>().Property(u => u.isActive).HasDefaultValue(true);
            builder.Entity<ApplicationUser>().Property(u => u.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDBContext).Assembly);
        }
        
    }
}
