using SmartTravel.Core.Models;

namespace SmartTravel.Core.Interfaces;

public interface IKullaniciServisi
{
    void KayitOl(string ad, string soyad, string eposta, string sifre);
    Kullanici? GirisYap(string eposta, string sifre);
}