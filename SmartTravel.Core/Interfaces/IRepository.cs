namespace SmartTravel.Core.Interfaces;

public interface IRepository<T> where T : class
{
    List<T> TumunuGetir();
    T? IdyeGoreGetir(int id);
    void Ekle(T nesne);
    void Guncelle(T nesne);
    void Sil(T nesne);
}