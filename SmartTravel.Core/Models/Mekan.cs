namespace SmartTravel.Core.Models;

public abstract class Mekan
{
    public int Id { get; set; }
    public int SehirId { get; set; }
    public Sehir? Sehir { get; set; }

    public string Ad { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public double Enlem { get; set; }
    public double Boylam { get; set; }

    private decimal _ortalamaFiyat;
    public decimal OrtalamaFiyat
    {
        get => _ortalamaFiyat;
        set
        {
            if (value < 0)
                throw new ArgumentException("Fiyat negatif olamaz.");
            _ortalamaFiyat = value;
        }
    }

    public List<RotaMekan> RotaMekanlar { get; set; } = new();
    public List<Favori> Favoriler { get; set; } = new();

    public abstract string Tur { get; }
    public abstract string GetDetayBilgi();

    public override string ToString() => $"{Ad} ({Tur})";
}