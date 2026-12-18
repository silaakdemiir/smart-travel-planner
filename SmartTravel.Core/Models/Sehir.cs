namespace SmartTravel.Core.Models;

public class Sehir
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string Tarihce { get; set; } = string.Empty;

    public List<Mekan> Mekanlar { get; set; } = new();

    public override string ToString()
    {
        return Ad;
    }
}