using Microsoft.EntityFrameworkCore;
using Task.Domain.Entities;

namespace Task.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Office> Offices { get; set; }
        public DbSet<Phone> Phones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка Office
            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasKey(e => e.Id);

                // Настройка вложенного типа Coordinates
                entity.OwnsOne(e => e.Coordinates, coordinates =>
                {
                    coordinates.Property(c => c.Latitude).IsRequired();
                    coordinates.Property(c => c.Longitude).IsRequired();
                });

                // Настройка связи с телефонами
                entity.HasMany(e => e.Phones)
                    .WithOne(p => p.Office)
                    .HasForeignKey(p => p.OfficeId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Настройка свойств
                entity.Property(e => e.Code).HasMaxLength(50);
                entity.Property(e => e.Uuid).HasMaxLength(100);
                entity.Property(e => e.CountryCode).IsRequired().HasMaxLength(50);
                entity.Property(e => e.AddressRegion).HasMaxLength(100);
                entity.Property(e => e.AddressCity).HasMaxLength(100);
                entity.Property(e => e.AddressStreet).HasMaxLength(500);
                entity.Property(e => e.AddressHouseNumber).HasMaxLength(100);
                entity.Property(e => e.WorkTime).IsRequired().HasMaxLength(1000);
            });

            // Настройка Phone
            modelBuilder.Entity<Phone>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Additional).HasMaxLength(200);
            });
        }
    }
}