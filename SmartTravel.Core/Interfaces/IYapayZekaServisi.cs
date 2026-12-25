using SmartTravel.Core.Models;

namespace SmartTravel.Core.Interfaces;

public interface IYapayZekaServisi
{
    Task<RotaOnerisi> RotaOner(Sehir sehir, List<Mekan> mekanlar, int gunSayisi, string ilgiAlani, decimal butce);
}