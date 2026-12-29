# Smart Travel Planner

C# ve Windows Forms kullanılarak geliştirilmiş bir seyahat planlama masaüstü uygulaması. Kullanıcı şehirleri ve bu şehirlerdeki mekanları kaydeder, gezi rotası oluşturur, mekanları günlere yerleştirir ve harcamasını bütçesiyle karşılaştırır.

Uygulamadaki Akıllı Rota Asistanı, Google Gemini API kullanarak seçilen şehrin kayıtlı mekanlarından gün sayısına, ilgi alanına ve bütçeye uygun bir gezi programı önerir. Beğenilen öneri tek tuşla rota olarak kaydedilir.

## Kullanılan Teknolojiler

* C# ve .NET 10 (Windows Forms)
* DevExpress WinForms 26.1
* Entity Framework Core 10
* SQLite
* Google Gemini API
* Inno Setup
* Visual Studio 2026
* Git ve GitHub

## Kurulum ve Çalıştırma

1. Repoyu bilgisayarına klonla:
   `git clone https://github.com/silaakdemiir/smart-travel-planner.git`
2. `SmartTravel.slnx` dosyasını Visual Studio ile aç.
3. Gerekli NuGet paketlerinin yüklenmesini bekle. Arayüz için DevExpress 26.1 kurulu olmalıdır.
4. `SmartTravel.Desktop` projesini başlangıç projesi yap.
5. F5 tuşuna basarak uygulamayı çalıştır. Veritabanı ilk açılışta otomatik oluşur.

Akıllı Rota Asistanı için bir Gemini API anahtarı gerekir. Anahtar repoda yer almaz, PowerShell ile tanımlanır:

`setx GEMINI_API_KEY "kendi_anahtarin"`

Tanımlamadan sonra Visual Studio kapatılıp yeniden açılmalıdır.

## Temel Özellikler

* **Kayıt ve Giriş:** E-posta ve şifre ile hesap oluşturulur. Şifreler veritabanında SHA256 özeti olarak saklanır.
* **Ana Sayfa:** Kayıtlı şehir, mekan ve rota sayılarını, şehir kartlarını ve kısayolları gösterir.
* **Şehir Yönetimi:** Şehir ekleme, listeleme, tablo üzerinden güncelleme ve silme işlemleri yapılır.
* **Mekan Yönetimi:** Seçilen şehre Tarihi Mekan, Müze, Restoran veya Konaklama türünde mekan eklenir.
* **Rota Planlama:** Tarih aralığı ve bütçe girilerek rota oluşturulur, mekanlar günlere eklenir.
* **Bütçe Kontrolü:** Toplam maliyet hesaplanır, konaklama ücreti gece sayısıyla çarpılır. Bütçe aşılırsa uyarı verilir.
* **Akıllı Rota Asistanı:** Yapay zekâ ile günlere bölünmüş gezi programı önerilir ve rota olarak kaydedilir.
* **PDF Rapor:** Rota bilgileri PDF dosyası olarak alınır.

## Proje Yapısı

* **SmartTravel.Core:** Model sınıfları, arayüzler ve iş mantığını yürüten servisler.
* **SmartTravel.Data:** Veritabanı bağlantısı, Repository sınıfı ve migration dosyaları.
* **SmartTravel.Desktop:** Kullanıcının gördüğü DevExpress formları.

## Nesne Tabanlı Programlama Kavramları

* **Kalıtım:** `TarihiMekan`, `Muze`, `Restoran` ve `Konaklama` sınıfları `Mekan` sınıfından türer.
* **Çok Biçimlilik:** Her mekan türü kendi tür adını ve detay bilgisini üretir.
* **Soyutlama:** `Mekan` soyut sınıfı ile `IRepository`, `IKullaniciServisi` ve `IYapayZekaServisi` arayüzleri kullanılır.
* **Kapsülleme:** Kullanıcının adı, soyadı ve e-posta adresi kaydedilmeden önce kontrol edilir.
* **Generic Yapı:** `Repository<T>` sınıfı bütün tablolar için ortak kullanılır.

## Bilinen Sınırlamalar ve Notlar

* Uygulama Windows üzerinde çalışır.
* Veriler bilgisayardaki `smarttravel.db` dosyasında saklanır.
* Şifre en az 8 karakter olmalıdır.
* Akıllı Rota Asistanı internet bağlantısı ve API anahtarı gerektirir, ücretsiz kullanımda istek sınırı vardır.
* Asistanda gün sayısı 1 ile 7 arasında olmalı ve seçilen şehirde kayıtlı mekan bulunmalıdır.
* Aynı mekan bir rotaya iki kez eklenemez.
* Mekan fiyatları örnek verilerdir, güncel fiyatları yansıtmayabilir.
* Geliştirme sürecinde kod yazımı ve hata çözümü için yapay zekâ asistanından yararlanılmıştır.

## Öğrenci

Sıla Akdemir - 260541319
