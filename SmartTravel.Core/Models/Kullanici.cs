using System.Net.Mail;

namespace SmartTravel.Core.Models;

public class Kullanici
{
    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private string _eposta = string.Empty;

    public int Id { get; set; }

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ad boş olamaz.");
            _ad = value.Trim();
        }
    }

    public string Soyad
    {
        get => _soyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Soyad boş olamaz.");
            _soyad = value.Trim();
        }
    }

    public string Eposta
    {
        get => _eposta;
        set
        {
            if (!EpostaGecerliMi(value))
                throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
            _eposta = value.Trim().ToLowerInvariant();
        }
    }

    public string SifreHash { get; set; } = string.Empty;
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    public List<Rota> Rotalar { get; set; } = new();
    public List<Favori> Favoriler { get; set; } = new();

    public string TamAd => $"{Ad} {Soyad}";

    public static bool EpostaGecerliMi(string eposta)
    {
        if (string.IsNullOrWhiteSpace(eposta))
            return false;

        return eposta.Contains("@") && eposta.Contains(".");
    
}
}