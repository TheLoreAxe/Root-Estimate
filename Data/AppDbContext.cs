using Microsoft.EntityFrameworkCore;
using Root_Estimate.Models;

namespace Root_Estimate.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor for Dependency Injection
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // The Tables
        public DbSet<Quote> Quotes { get; set; }
        public DbSet<ServiceItem> QuoteItems { get; set; }

        // Configuration (Setting up the One-to-Many relationship)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Quote>()
                .HasMany(q => q.Items)      // One Quote has many Items
                .WithOne(i => i.Quote)      // One Item belongs to one Quote
                .HasForeignKey(i => i.QuoteId) // Connected by QuoteId
                .OnDelete(DeleteBehavior.Cascade); // If you delete a Quote, delete its Items too automatically
        }
    }
}