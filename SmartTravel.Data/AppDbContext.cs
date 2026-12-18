using Microsoft.EntityFrameworkCore;
using SmartTravel.Core.Models;

namespace SmartTravel.Data;

public class AppDbContext : DbContext
{
    public DbSet<Kullanici> Kullanicilar { get; set; }
    public DbSet<Sehir> Sehirler { get; set; }
    public DbSet<Mekan> Mekanlar { get; set; }
    public DbSet<TarihiMekan> TarihiMekanlar { get; set; }
    public DbSet<Muze> Muzeler { get; set; }
    public DbSet<Restoran> Restoranlar { get; set; }
    public DbSet<Konaklama> Konaklamalar { get; set; }
    public DbSet<Rota> Rotalar { get; set; }
    public DbSet<RotaMekan> RotaMekanlar { get; set; }
    public DbSet<Favori> Favoriler { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=smarttravel.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aynı e-posta ile iki kayıt olamaz
        modelBuilder.Entity<Kullanici>()
            .HasIndex(k => k.Eposta)
            .IsUnique();
    }
}