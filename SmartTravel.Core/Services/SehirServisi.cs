using SmartTravel.Core.Interfaces;
using SmartTravel.Core.Models;

namespace SmartTravel.Core.Services;

public class SehirServisi
{
    private IRepository<Sehir> _repository;

    public SehirServisi(IRepository<Sehir> repository)
    {
        _repository = repository;
    }

    public List<Sehir> Listele()
    {
        return _repository.TumunuGetir();
    }

    public void Ekle(string ad, string aciklama, string tarihce)
    {
        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new Exception("Şehir adı boş olamaz.");
        }

        foreach (Sehir s in _repository.TumunuGetir())
        {
            if (s.Ad.ToLower() == ad.Trim().ToLower())
            {
                throw new Exception("Bu şehir zaten kayıtlı.");
            }
        }

        Sehir yeni = new Sehir();
        yeni.Ad = ad.Trim();
        yeni.Aciklama = aciklama;
        yeni.Tarihce = tarihce;
        _repository.Ekle(yeni);
    }

    public void Guncelle(Sehir sehir)
    {
        if (string.IsNullOrWhiteSpace(sehir.Ad))
        {
            throw new Exception("Şehir adı boş olamaz.");
        }
        _repository.Guncelle(sehir);
    }

    public void Sil(Sehir sehir)
    {
        _repository.Sil(sehir);
    }
}