using SmartTravel.Core.Interfaces;
using SmartTravel.Core.Models;

namespace SmartTravel.Core.Services;

public class MekanServisi
{
    private IRepository<Mekan> _repository;

    public MekanServisi(IRepository<Mekan> repository)
    {
        _repository = repository;
    }

    public List<Mekan> Listele()
    {
        return _repository.TumunuGetir();
    }

    public List<Mekan> SehreGoreListele(int sehirId)
    {
        List<Mekan> sonuc = new List<Mekan>();
        foreach (Mekan m in _repository.TumunuGetir())
        {
            if (m.SehirId == sehirId)
            {
                sonuc.Add(m);
            }
        }
        return sonuc;
    }

    public void Ekle(Mekan mekan)
    {
        if (string.IsNullOrWhiteSpace(mekan.Ad))
        {
            throw new Exception("Mekan adı boş olamaz.");
        }
        if (mekan.SehirId <= 0)
        {
            throw new Exception("Önce bir şehir seçmelisiniz.");
        }
        _repository.Ekle(mekan);
    }

    public void Guncelle(Mekan mekan)
    {
        if (string.IsNullOrWhiteSpace(mekan.Ad))
        {
            throw new Exception("Mekan adı boş olamaz.");
        }
        _repository.Guncelle(mekan);
    }

    public void Sil(Mekan mekan)
    {
        _repository.Sil(mekan);
    }
}