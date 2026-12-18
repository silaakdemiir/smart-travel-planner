namespace SmartTravel.Core.Models;

public class Konaklama : Mekan
{
    public int YildizSayisi { get; set; }

    public override string Tur => "Konaklama";

    public override string GetDetayBilgi() =>
        $"{Ad} - {YildizSayisi} yıldız, Gecelik: {OrtalamaFiyat:C}";
}