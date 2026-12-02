using ChatBot.Models;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using System.Text;

namespace ChatBot.Services
{
    public class GeminiServisi : IYapayZekaServisi
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GeminiServisi(HttpClient httpClient, IConfiguration ayarlar)
        {
            _httpClient = httpClient;
            _apiKey = ayarlar["Gemini:APIKey"]
            ?? throw new InvalidOperationException("Gemini API anahtarı bulunamadı."); 
        }

        public async Task<string> CevapUret(KullaniciIstegi istek)
        {
            var icerikListesi = new List<object>();

            if (istek.GecmisMesajlar != null)
            {
                foreach (var mesaj in istek.GecmisMesajlar)
                {
                    icerikListesi.Add(new
                    {
                        role = mesaj.Rol, 
                        parts = new[] { new { text = mesaj.Metin } }
                    });
                }
            }

            var parcalar = new List<object>();

            if (!string.IsNullOrEmpty(istek.SoruMetni))
            {
                parcalar.Add(new { text = istek.SoruMetni });
            }

            if (!string.IsNullOrEmpty(istek.ResimBase64))
            {
                parcalar.Add(new { inlineData = new { mimeType = "image/jpeg", data = istek.ResimBase64 } });
            }

            icerikListesi.Add(new { role = "user", parts = parcalar.ToArray() });

            var googlePaketi = new { contents = icerikListesi };

            string hazirlanmis_paket = JsonSerializer.Serialize(googlePaketi);
            var istek_icerigi = new StringContent(hazirlanmis_paket, Encoding.UTF8, "application/json");

            string apiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";
            
            HttpResponseMessage httpYaniti = await _httpClient.PostAsync(apiUrl, istek_icerigi);
            string okunanCevap = await httpYaniti.Content.ReadAsStringAsync();

            if ((int)httpYaniti.StatusCode == 429)
            {
                return "Hata: Ücretsiz yapay zeka limitimiz dolmuştur. Lütfen daha sonra tekrar deneyin.";
            }

            if (!httpYaniti.IsSuccessStatusCode)
            {
                return $"Hata: Google Sunucu Hatası: {okunanCevap}";
            }

            var jsonAyarlari = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var googleVerisi = JsonSerializer.Deserialize<GeminiYaniti>(okunanCevap, jsonAyarlari);

            string? yapayZekaCevabi = googleVerisi?.candidates?[0]?.content?.parts?[0]?.text;
            
            return yapayZekaCevabi ?? "Cevap alınamadı.";
        }
    }
}