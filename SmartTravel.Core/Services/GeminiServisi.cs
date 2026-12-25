using System.Text;
using System.Text.Json;
using SmartTravel.Core.Interfaces;
using SmartTravel.Core.Models;

namespace SmartTravel.Core.Services;

public class GeminiServisi : IYapayZekaServisi
{
    private static HttpClient _http = new HttpClient();

    public async Task<RotaOnerisi> RotaOner(Sehir sehir, List<Mekan> mekanlar, int gunSayisi, string ilgiAlani, decimal butce)
    {
        string? anahtar = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        if (string.IsNullOrWhiteSpace(anahtar))
        {
            throw new Exception("GEMINI_API_KEY bulunamadı.");
        }

        string? model = Environment.GetEnvironmentVariable("GEMINI_MODEL");
        if (string.IsNullOrWhiteSpace(model))
        {
            model = "gemini-3.5-flash-lite";
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Sen bir seyahat planlama asistanısın.");
        sb.AppendLine("Şehir: " + sehir.Ad);
        sb.AppendLine("Gün sayısı: " + gunSayisi);
        sb.AppendLine("İlgi alanı: " + ilgiAlani);
        sb.AppendLine("Toplam bütçe: " + butce + " TL");
        sb.AppendLine("Kullanabileceğin mekanlar (Id | Ad | Tür | Fiyat):");
        foreach (Mekan m in mekanlar)
        {
            sb.AppendLine(m.Id + " | " + m.Ad + " | " + m.Tur + " | " + m.OrtalamaFiyat + " TL");
        }
        sb.AppendLine("Sadece listedeki Id değerlerini kullan. Aynı mekanı iki kez kullanma.");
        sb.AppendLine("Toplam fiyat bütçeyi aşmasın.");
        sb.AppendLine("Cevabı sadece şu JSON biçiminde ver:");
        sb.AppendLine("{\"aciklama\": \"kısa açıklama\", \"gunler\": [{\"gun\": 1, \"mekanIdler\": [1, 2]}]}");

        string istekMetni = "{\"contents\":[{\"parts\":[{\"text\":" + JsonSerializer.Serialize(sb.ToString()) + "}]}],\"generationConfig\":{\"responseMimeType\":\"application/json\"}}";

        string adres = "https://generativelanguage.googleapis.com/v1beta/models/" + model + ":generateContent";
        HttpRequestMessage mesaj = new HttpRequestMessage(HttpMethod.Post, adres);
        mesaj.Headers.Add("x-goog-api-key", anahtar);
        mesaj.Content = new StringContent(istekMetni, Encoding.UTF8, "application/json");

        HttpResponseMessage cevap = await _http.SendAsync(mesaj);
        string govde = await cevap.Content.ReadAsStringAsync();

        if (!cevap.IsSuccessStatusCode)
        {
            if ((int)cevap.StatusCode == 429)
            {
                throw new Exception("İstek sınırına ulaşıldı. Biraz bekleyip tekrar deneyin.");
            }
            string kisa = govde;
            if (kisa.Length > 400)
            {
                kisa = kisa.Substring(0, 400);
            }
            throw new Exception("Yapay zeka servisi hata verdi. Kod: " + (int)cevap.StatusCode + "\n" + kisa);
        }

        JsonDocument belge = JsonDocument.Parse(govde);
        string metin = "";
        JsonElement parcalar = belge.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts");
        foreach (JsonElement parca in parcalar.EnumerateArray())
        {
            if (parca.TryGetProperty("text", out JsonElement metinElemani))
            {
                metin += metinElemani.GetString();
            }
        }

        metin = metin.Replace("```json", "").Replace("```", "").Trim();

        JsonSerializerOptions secenek = new JsonSerializerOptions();
        secenek.PropertyNameCaseInsensitive = true;
        RotaOnerisi? oneri = JsonSerializer.Deserialize<RotaOnerisi>(metin, secenek);
        if (oneri == null)
        {
            throw new Exception("Yapay zeka cevabı okunamadı.");
        }

        List<int> kullanilanlar = new List<int>();
        foreach (OneriGunu gun in oneri.Gunler)
        {
            List<int> temiz = new List<int>();
            foreach (int id in gun.MekanIdler)
            {
                bool listedeVar = false;
                foreach (Mekan m in mekanlar)
                {
                    if (m.Id == id)
                    {
                        listedeVar = true;
                    }
                }
                if (listedeVar && !kullanilanlar.Contains(id))
                {
                    temiz.Add(id);
                    kullanilanlar.Add(id);
                }
            }
            gun.MekanIdler = temiz;
        }

        return oneri;
    }
}