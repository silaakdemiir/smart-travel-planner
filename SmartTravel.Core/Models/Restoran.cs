namespace SmartTravel.Core.Models;

public class Restoran : Mekan
{
    public string MutfakTuru { get; set; } = string.Empty;

    public override string Tur => "Restoran";

    public override string GetDetayBilgi() =>
        $"{Ad} - Mutfak: {MutfakTuru}, Ortalama fiyat: {OrtalamaFiyat:C}";
}