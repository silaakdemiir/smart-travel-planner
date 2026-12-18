namespace SmartTravel.Core.Models;

public class Muze : Mekan
{
    public bool MuzeKartGecerliMi { get; set; }
    public string CalismaSaatleri { get; set; } = string.Empty;

    public override string Tur => "Müze";

    public override string GetDetayBilgi() =>
        $"{Ad} - Müze kart: {(MuzeKartGecerliMi ? "Geçerli" : "Geçersiz")}, Saatler: {CalismaSaatleri}";
}