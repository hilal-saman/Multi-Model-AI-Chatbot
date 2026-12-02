using Microsoft.AspNetCore.Mvc;
using ChatBot.Models;
using ChatBot.Services;

namespace ChatBot.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly IConfiguration _ayarlar;
        private readonly HttpClient _httpClient;

        public ChatController(IConfiguration gelen_ayarlar, HttpClient gelen_httpclient)
        {
            _ayarlar = gelen_ayarlar;
            _httpClient = gelen_httpclient;
        }

        [HttpPost]
        public async Task<IActionResult> MesajAl([FromBody] KullaniciIstegi gelen_mesaj)
        {
            IYapayZekaServisi secilenBot;

            if (gelen_mesaj.SecilenModel == "groq")
            {
                secilenBot = new GroqServisi(_httpClient, _ayarlar); 
            }
            else
            {
                secilenBot = new GeminiServisi(_httpClient, _ayarlar);
            }

            string yapayZekaCevabi = await secilenBot.CevapUret(gelen_mesaj);

            if (yapayZekaCevabi.StartsWith("Hata:"))
            {
                return BadRequest(new { hata = true, mesaj = yapayZekaCevabi });
            }

            return Ok(new { cevap = yapayZekaCevabi });
        }
    }
}