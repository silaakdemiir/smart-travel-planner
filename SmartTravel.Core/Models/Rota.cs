namespace SmartTravel.Core.Models;

public class Rota
{
   
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public Kullanici? Kullanici { get; set; }

    public string Ad { get; set; } = string.Empty;
    public DateTime BaslangicTarihi { get; set; } = DateTime.Today;
    public DateTime BitisTarihi { get; set; } = DateTime.Today.AddDays(1);
    public decimal Butce { get; set; }

    public List<RotaMekan> RotaMekanlar { get; set; } = new();
}