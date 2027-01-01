using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Infrastructure.Data
{
    public class UrlShortenerDbContext : DbContext
    {
        public UrlShortenerDbContext(DbContextOptions<UrlShortenerDbContext> options) : base(options){ }
        public DbSet<Url> Urls { get; set; } = null!;
        public DbSet<UrlClick> UrlClicks { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UrlClick>()
                .HasOne(uc => uc.Url)
                .WithMany(u => u.Clicks)
                .HasForeignKey(uc => uc.UrlId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Url>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.OriginalUrl)
                    .IsRequired();

                entity.Property(u => u.NormalizedUrl)
                    .IsRequired();

                entity.Property(u => u.ShortCode)
                    .IsRequired()
                    .HasMaxLength(6);

                entity.HasIndex(u => u.ShortCode)
                    .IsUnique()
                    .HasDatabaseName("IX_Urls_ShortCode");

                entity.HasIndex(u => u.NormalizedUrl);
            });

        }
    }
}
