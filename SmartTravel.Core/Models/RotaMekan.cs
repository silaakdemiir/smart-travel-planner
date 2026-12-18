namespace SmartTravel.Core.Models;

public class RotaMekan
{
    public int Id { get; set; }
    public int RotaId { get; set; }
    public Rota? Rota { get; set; }
    public int MekanId { get; set; }
    public Mekan? Mekan { get; set; }

    public int Gun { get; set; } = 1;
    public int Sira { get; set; } = 1;
}