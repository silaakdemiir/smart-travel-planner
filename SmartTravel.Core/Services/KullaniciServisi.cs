using System.Security.Cryptography;
using System.Text;
using SmartTravel.Core.Interfaces;
using SmartTravel.Core.Models;

namespace SmartTravel.Core.Services;

public class KullaniciServisi : IKullaniciServisi
{
    private IRepository<Kullanici> _repository;

    public KullaniciServisi(IRepository<Kullanici> repository)
    {
        _repository = repository;
    }

    public void KayitOl(string ad, string soyad, string eposta, string sifre)
    {
        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < 8)
        {
            throw new Exception("Şifre en az 8 karakter olmalıdır.");
        }

        if (!Kullanici.EpostaGecerliMi(eposta))
        {
            throw new Exception("Geçerli bir e-posta adresi giriniz.");
        }

        // Aynı e-posta daha önce kayıtlı mı?
        string temizEposta = eposta.Trim().ToLower();
        foreach (Kullanici k in _repository.TumunuGetir())
        {
            if (k.Eposta == temizEposta)
            {
                throw new Exception("Bu e-posta adresi zaten kayıtlı.");
            }
        }

        Kullanici yeni = new Kullanici();
        yeni.Ad = ad;
        yeni.Soyad = soyad;
        yeni.Eposta = eposta;
        yeni.SifreHash = SifreyiHashle(sifre);

        _repository.Ekle(yeni);
    }

    public Kullanici? GirisYap(string eposta, string sifre)
    {
        string temizEposta = eposta.Trim().ToLower();
        string hash = SifreyiHashle(sifre);

        foreach (Kullanici k in _repository.TumunuGetir())
        {
            if (k.Eposta == temizEposta && k.SifreHash == hash)
            {
                return k;
            }
        }

        return null;
    }

    private string SifreyiHashle(string sifre)
    {
        byte[] bytelar = Encoding.UTF8.GetBytes(sifre);
        byte[] hash = SHA256.HashData(bytelar);
        return Convert.ToHexString(hash);
    }
}