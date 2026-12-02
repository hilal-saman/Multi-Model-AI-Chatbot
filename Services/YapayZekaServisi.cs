using ChatBot.Models;

namespace ChatBot.Services
{
    public interface IYapayZekaServisi
    {
        Task<string> CevapUret(KullaniciIstegi istek);
    }
}