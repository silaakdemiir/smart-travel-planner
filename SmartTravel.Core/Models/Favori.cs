namespace SmartTravel.Core.Models;

public class Favori
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public Kullanici? Kullanici { get; set; }
    public int MekanId { get; set; }
    public Mekan? Mekan { get; set; }
    public DateTime EklenmeTarihi { get; set; } = DateTime.Now;
}