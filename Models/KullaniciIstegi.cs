using System.Collections.Generic;

namespace ChatBot.Models
{
    public class KullaniciIstegi
    {
        public string SoruMetni { get; set; } = default!;
        public string? ResimBase64 { get; set; }
        public List<Mesaj>? GecmisMesajlar { get; set; } 
        public string? SecilenModel { get; set; }
    }

    public class Mesaj
    {
        public string Rol { get; set; } = default!;
        public string Metin { get; set; } = default!;
    }
}