using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using tiny_url.Models;

namespace tiny_url
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<TinyUrl> Urls => Set<TinyUrl>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TinyUrl>().HasIndex(u => u.ShortCode).IsUnique();
        }
    }
}
