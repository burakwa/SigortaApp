using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class AyarService
{
    public const string HatirlatmaGunuAnahtar = "HatirlatmaGunu";

    public async Task<string?> GetirAsync(string anahtar)
    {
        using var db = new AppDbContext();
        return (await db.Ayarlar.AsNoTracking().FirstOrDefaultAsync(a => a.Anahtar == anahtar))?.Deger;
    }

    public async Task KaydetAsync(string anahtar, string deger)
    {
        using var db = new AppDbContext();
        var mevcut = await db.Ayarlar.FirstOrDefaultAsync(a => a.Anahtar == anahtar);
        if (mevcut == null)
            db.Ayarlar.Add(new Models.Ayar { Anahtar = anahtar, Deger = deger });
        else
            mevcut.Deger = deger;
        await db.SaveChangesAsync();
    }

    public async Task<int> HatirlatmaGunuAsync()
    {
        var deger = await GetirAsync(HatirlatmaGunuAnahtar);
        return int.TryParse(deger, out int gun) && gun is >= 1 and <= 365 ? gun : 30;
    }

    public Task HatirlatmaGunuKaydetAsync(int gun) =>
        KaydetAsync(HatirlatmaGunuAnahtar, Math.Clamp(gun, 1, 365).ToString());

    public async Task<VeriSayilari> VeriSayilariAsync()
    {
        using var db = new AppDbContext();
        return new VeriSayilari
        {
            MusteriSayisi = await db.Musteriler.CountAsync(),
            PoliceSayisi = await db.Policeler.CountAsync(),
            HasarSayisi = await db.Hasarlar.CountAsync(),
            ProvizyonSayisi = await db.Provizyonlar.CountAsync(),
            ZeyilSayisi = await db.Zeyiller.CountAsync(),
            OdemeSayisi = await db.Odemeler.CountAsync(),
            AileBireyiSayisi = await db.AileBireyleri.CountAsync(),
            SaglikBeyaniSayisi = await db.SaglikBeyanlari.CountAsync(),
            UrunSayisi = await db.Urunler.CountAsync(),
            TeminatSayisi = await db.Teminatlar.CountAsync(),
            TarifeSayisi = await db.Tarifeler.CountAsync(),
            VergiSayisi = await db.Vergiler.CountAsync(),
            KisaDonemSayisi = await db.KisaDonemOranlari.CountAsync(),
            KurumSayisi = await db.Kurumlar.CountAsync(),
            KullaniciSayisi = await db.Kullanicilar.CountAsync()
        };
    }

    public async Task<Sonuc> DemoVeriyiSifirlaAsync()
    {
        var (musteri, police) = await DemoVeri.SifirlaVeYukleAsync();
        return Sonuc.Ok($"Demo verisi yeniden yüklendi: {musteri} müşteri, {police} poliçe.");
    }
}
