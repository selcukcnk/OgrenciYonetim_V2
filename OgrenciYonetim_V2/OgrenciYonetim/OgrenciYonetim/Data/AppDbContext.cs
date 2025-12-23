using Microsoft.EntityFrameworkCore;
using OgrenciYonetim.Modeller;

using System.Collections.Generic;
using System.Reflection.Emit;

namespace OgrenciYonetim.Data;

public class AppDbContext : DbContext
{
    public DbSet<Ogrenci> Ogrenciler => Set<Ogrenci>();
    public DbSet<Sinif> Siniflar => Set<Sinif>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Kendi SQL Server bağlantı dizini buraya yazmalısın
        optionsBuilder.UseSqlServer("Server=.;Database=OkulDb;Trusted_Connection=True;TrustServerCertificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ogrenci Fluent API
        modelBuilder.Entity<Ogrenci>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Ad).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Soyad).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Numara).IsRequired().HasMaxLength(20);

            // One-to-Many İlişki
            entity.HasOne(d => d.Sinif)
                  .WithMany(p => p.Ogrenciler)
                  .HasForeignKey(d => d.SinifId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Sinif Fluent API
        modelBuilder.Entity<Sinif>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SinifAdi).IsRequired().HasMaxLength(30);
        });

        // Kullanici Fluent API
        modelBuilder.Entity<Kullanici>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.KullaniciAd).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Sifre).IsRequired();
        });
    }
}