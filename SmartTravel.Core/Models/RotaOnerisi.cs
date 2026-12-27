namespace SmartTravel.Core.Models;

public class OneriGunu
{
    public int Gun { get; set; }
    public List<int> MekanIdler { get; set; } = new List<int>();
}

public class RotaOnerisi
{
    public string Aciklama { get; set; } = string.Empty;
    public int KonaklamaId { get; set; }
    public List<OneriGunu> Gunler { get; set; } = new List<OneriGunu>();
}