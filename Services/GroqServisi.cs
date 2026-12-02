using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ChatBot.Models;

namespace ChatBot.Services
{
    public class GroqServisi : IYapayZekaServisi
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GroqServisi(HttpClient httpClient, IConfiguration ayarlar)
        {
            _httpClient = httpClient;
            _apiKey = ayarlar["Groq:APIKey"]
                ?? throw new InvalidOperationException("Groq API anahtarı bulunamadı.");
        }

        public async Task<string> CevapUret(KullaniciIstegi istek)
        {
            var mesajListesi = new List<object>();

            if (istek.GecmisMesajlar != null)
            {
                foreach (var mesaj in istek.GecmisMesajlar)
                {
                    string rol;
                    if (mesaj.Rol == "model")
                    {
                        rol = "assistant";
                    }
                    else
                    {
                        rol = "user";
                    }
                    
                    mesajListesi.Add(new { role = rol, content = mesaj.Metin });
                }
            }

            mesajListesi.Add(new { role = "user", content = istek.SoruMetni });

            var groqPaketi = new { model = "openai/gpt-oss-20b", messages = mesajListesi };
            string hazirlanmis_paket = JsonSerializer.Serialize(groqPaketi);
            var istek_icerigi = new StringContent(hazirlanmis_paket, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            var yanit = await _httpClient.PostAsync("https://api.groq.com/openai/v1/chat/completions", istek_icerigi);

            string okunanCevap = await yanit.Content.ReadAsStringAsync();

            if (!yanit.IsSuccessStatusCode)
            {
                return $"Groq Hatası: {okunanCevap}";
            }

            using var jsonBelge = JsonDocument.Parse(okunanCevap);
            string? yapayZekaCevabi = jsonBelge.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return yapayZekaCevabi ?? "Cevap alınamadı.";
        }
    }
}