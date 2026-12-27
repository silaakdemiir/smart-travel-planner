using SmartTravel.Core.Interfaces;
using SmartTravel.Core.Models;

namespace SmartTravel.Core.Services;

// Gridde göstermek için küçük yardımcı sınıf
public class RotaSatiri
{
    public int Gun { get; set; }
    public int Sira { get; set; }
    public string MekanAdi { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public decimal Fiyat { get; set; }
    public RotaMekan? Kayit { get; set; }
}

public class RotaServisi
{
    private IRepository<Rota> _rotaRepo;
    private IRepository<RotaMekan> _rotaMekanRepo;
    private IRepository<Mekan> _mekanRepo;

    public RotaServisi(IRepository<Rota> rotaRepo, IRepository<RotaMekan> rotaMekanRepo, IRepository<Mekan> mekanRepo)
    {
        _rotaRepo = rotaRepo;
        _rotaMekanRepo = rotaMekanRepo;
        _mekanRepo = mekanRepo;
    }

    public List<Rota> KullaniciRotalari(int kullaniciId)
    {
        List<Rota> sonuc = new List<Rota>();
        foreach (Rota r in _rotaRepo.TumunuGetir())
        {
            if (r.KullaniciId == kullaniciId)
            {
                sonuc.Add(r);
            }
        }
        return sonuc;
    }

    public Rota RotaOlustur(int kullaniciId, string ad, DateTime baslangic, DateTime bitis, decimal butce)
    {
        if (string.IsNullOrWhiteSpace(ad))
        {
            throw new Exception("Rota adı boş olamaz.");
        }
        if (bitis < baslangic)
        {
            throw new Exception("Bitiş tarihi başlangıç tarihinden önce olamaz.");
        }
        if (butce < 0)
        {
            throw new Exception("Bütçe negatif olamaz.");
        }

        Rota rota = new Rota();
        rota.KullaniciId = kullaniciId;
        rota.Ad = ad.Trim();
        rota.BaslangicTarihi = baslangic;
        rota.BitisTarihi = bitis;
        rota.Butce = butce;
        _rotaRepo.Ekle(rota);
        return rota;
    }

    public void RotaSil(Rota rota)
    {
        foreach (RotaMekan rm in _rotaMekanRepo.TumunuGetir())
        {
            if (rm.RotaId == rota.Id)
            {
                _rotaMekanRepo.Sil(rm);
            }
        }
        _rotaRepo.Sil(rota);
    }

    public List<RotaSatiri> RotaSatirlari(int rotaId)
    {
        List<RotaSatiri> sonuc = new List<RotaSatiri>();

        int gece = 1;
        Rota? rota = _rotaRepo.IdyeGoreGetir(rotaId);
        if (rota != null)
        {
            gece = (rota.BitisTarihi.Date - rota.BaslangicTarihi.Date).Days;
            if (gece < 1)
            {
                gece = 1;
            }
        }

        foreach (RotaMekan rm in _rotaMekanRepo.TumunuGetir())
        {
            if (rm.RotaId != rotaId) continue;

            Mekan? mekan = _mekanRepo.IdyeGoreGetir(rm.MekanId);
            if (mekan == null) continue;

            RotaSatiri satir = new RotaSatiri();
            satir.Gun = rm.Gun;
            satir.Sira = rm.Sira;
            satir.MekanAdi = mekan.Ad;
            satir.Tur = mekan.Tur;
            satir.Fiyat = mekan.OrtalamaFiyat;
            satir.Kayit = rm;

            if (mekan is Konaklama)
            {
                satir.Fiyat = mekan.OrtalamaFiyat * gece;
                satir.MekanAdi = mekan.Ad + " (" + mekan.OrtalamaFiyat + " TL x " + gece + " gece)";
            }

            sonuc.Add(satir);
        }
        return sonuc.OrderBy(s => s.Gun).ThenBy(s => s.Sira).ToList();
    }

    public void MekanEkle(Rota rota, int mekanId, int gun)
    {
        int gunSayisi = (rota.BitisTarihi.Date - rota.BaslangicTarihi.Date).Days + 1;
        if (gun < 1 || gun > gunSayisi)
        {
            throw new Exception("Gün 1 ile " + gunSayisi + " arasında olmalıdır.");
        }

        int sira = 1;
        foreach (RotaMekan rm in _rotaMekanRepo.TumunuGetir())
        {
            if (rm.RotaId != rota.Id) continue;
            if (rm.MekanId == mekanId)
            {
                throw new Exception("Bu mekan zaten rotada var.");
            }
            if (rm.Gun == gun)
            {
                sira++;
            }
        }

        RotaMekan yeni = new RotaMekan();
        yeni.RotaId = rota.Id;
        yeni.MekanId = mekanId;
        yeni.Gun = gun;
        yeni.Sira = sira;
        _rotaMekanRepo.Ekle(yeni);
    }

    public void MekanCikar(RotaMekan kayit)
    {
        _rotaMekanRepo.Sil(kayit);
    }

    public decimal ToplamMaliyet(int rotaId)
    {
        decimal toplam = 0;
        foreach (RotaSatiri s in RotaSatirlari(rotaId))
        {
            toplam += s.Fiyat;
        }
        return toplam;
    }
}