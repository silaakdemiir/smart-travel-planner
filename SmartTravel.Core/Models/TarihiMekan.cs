namespace SmartTravel.Core.Models;

public class TarihiMekan : Mekan
{
    public string Donem { get; set; } = string.Empty;

    public override string Tur => "Tarihi Mekan";

    public override string GetDetayBilgi() =>
        $"{Ad} - Dönem: {Donem}. {Aciklama}";
}