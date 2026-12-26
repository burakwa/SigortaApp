using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class DashboardService
{
    public const int VarsayilanHatirlatmaGunu = 30;

    public async Task<DashboardOzeti> GetirAsync()
    {
        using var db = new AppDbContext();
        var bugun = DateTime.Today;

        int hatirlatma = VarsayilanHatirlatmaGunu;
        var ayar = await db.Ayarlar.AsNoTracking().FirstOrDefaultAsync(a => a.Anahtar == AyarService.HatirlatmaGunuAnahtar);
        if (ayar != null && int.TryParse(ayar.Deger, out int g) && g is >= 1 and <= 365)
            hatirlatma = g;

        var sinir = bugun.AddDays(hatirlatma);

        int musteri = await db.Musteriler.CountAsync();
        int teklif = await db.Policeler.CountAsync(p => p.Durum == PoliceDurumu.Teklif);

        int bagli = await db.Policeler.CountAsync(p =>
            p.Durum == PoliceDurumu.Bagli && p.BitisTarihi >= bugun);

        var aktifPrimler = await db.Policeler
            .Where(p => p.Durum == PoliceDurumu.Bagli && p.BitisTarihi >= bugun)
            .Select(p => p.Prim)
            .ToListAsync();
        decimal aktifPrim = aktifPrimler.Sum();

        int bekleyen = await db.Hasarlar.CountAsync(h => h.Durum == HasarDurumu.Beklemede);

        int yaklasan = await db.Policeler.CountAsync(p =>
            p.Durum == PoliceDurumu.Bagli && p.BitisTarihi >= bugun && p.BitisTarihi <= sinir);

        int vadesiGecen = await db.Policeler.CountAsync(p =>
            p.Durum == PoliceDurumu.Bagli && p.BitisTarihi < bugun);

        var yaklasanlar = await db.Policeler.AsNoTracking().Include(p => p.Musteri)
            .Where(p => p.Durum == PoliceDurumu.Bagli && p.BitisTarihi >= bugun && p.BitisTarihi <= sinir)
            .OrderBy(p => p.BitisTarihi)
            .Take(50).ToListAsync();

        var gecenler = await db.Policeler.AsNoTracking().Include(p => p.Musteri)
            .Where(p => p.Durum == PoliceDurumu.Bagli && p.BitisTarihi < bugun)
            .OrderByDescending(p => p.BitisTarihi)
            .Take(50).ToListAsync();

        var satirlar = yaklasanlar.Concat(gecenler)
            .Take(50)
            .Select(p => SatirOlustur(p, bugun))
            .ToList();

        var sonHasarlar = await db.Hasarlar.AsNoTracking()
            .Include(h => h.Police).ThenInclude(p => p.Musteri)
            .OrderByDescending(h => h.HasarTarihi)
            .Take(8)
            .ToListAsync();

        var hasarSatirlari = sonHasarlar.Select(h => new SonHasarSatiri
        {
            Id = h.Id,
            PoliceId = h.PoliceId,
            PoliceNo = h.Police.PoliceNo,
            MusteriAdSoyad = h.Police.Musteri.AdSoyad,
            HasarTarihi = h.HasarTarihi,
            Tutar = h.Tutar,
            Durum = HasarService.DurumMetni(h.Durum),
            DurumKodu = h.Durum
        }).ToList();

        return new DashboardOzeti
        {
            ToplamMusteri = musteri,
            BagliPolice = bagli,
            TeklifSayisi = teklif,
            AktifPrim = aktifPrim,
            BekleyenHasar = bekleyen,
            YaklasanYenileme = yaklasan,
            VadesiGecen = vadesiGecen,
            HatirlatmaGunu = hatirlatma,
            Yenilemeler = satirlar,
            SonHasarlar = hasarSatirlari
        };
    }

    private static YenilemeSatiri SatirOlustur(Police p, DateTime bugun)
    {
        int kalan = (p.BitisTarihi.Date - bugun).Days;

        return new YenilemeSatiri
        {
            PoliceId = p.Id,
            PoliceNo = p.PoliceNo,
            MusteriAdSoyad = p.Musteri.AdSoyad,
            Telefon = p.Musteri.Telefon,
            BitisTarihi = p.BitisTarihi,
            KalanGun = kalan,
            Kalan = kalan < 0 ? $"{-kalan} gün geçti" : kalan == 0 ? "Bugün" : $"{kalan} gün",
            Prim = p.Prim
        };
    }
}
