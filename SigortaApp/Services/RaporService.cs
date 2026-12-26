using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class RaporService
{
    public async Task<RaporOzeti> OzetGetirAsync()
    {
        using var db = new AppDbContext();
        var today = DateTime.Today;

        var policeler = await db.Policeler.AsNoTracking()
            .Select(p => new { p.Durum, p.Prim, p.BitisTarihi })
            .ToListAsync();
        var baglilar = policeler.Where(p => p.Durum == PoliceDurumu.Bagli).ToList();

        var odemeler = await db.Odemeler.AsNoTracking()
            .Where(o => o.Police.Durum == PoliceDurumu.Bagli)
            .Select(o => new { o.Tutar, o.OdendiMi, o.VadeTarihi })
            .ToListAsync();

        var hasarlar = await db.Hasarlar.AsNoTracking()
            .Select(h => new { h.Tutar, h.Durum })
            .ToListAsync();

        return new RaporOzeti
        {
            MusteriSayisi = await db.Musteriler.CountAsync(),
            ToplamPolice = policeler.Count,
            AktifPolice = baglilar.Count(p => p.BitisTarihi.Date >= today),
            TeklifSayisi = policeler.Count(p => p.Durum == PoliceDurumu.Teklif),
            ToplamPrim = baglilar.Sum(p => p.Prim),
            TahsilEdilen = odemeler.Where(o => o.OdendiMi).Sum(o => o.Tutar),
            BekleyenTahsilat = odemeler.Where(o => !o.OdendiMi).Sum(o => o.Tutar),
            GecikmisTaksit = odemeler.Count(o => !o.OdendiMi && o.VadeTarihi.Date < today),
            ToplamHasar = hasarlar.Where(h => h.Durum != HasarDurumu.Reddedildi).Sum(h => h.Tutar),
            OdenenHasar = hasarlar.Where(h => h.Durum == HasarDurumu.Odendi).Sum(h => h.Tutar),
            HasarSayisi = hasarlar.Count,
            AcikHasarSayisi = hasarlar.Count(h => h.Durum == HasarDurumu.Beklemede || h.Durum == HasarDurumu.Onaylandi)
        };
    }

    public async Task<List<UrunRaporSatiri>> UrunRaporuAsync()
    {
        using var db = new AppDbContext();
        var today = DateTime.Today;

        var urunler = await db.Urunler.AsNoTracking().OrderBy(u => u.Ad).ToListAsync();
        var policeler = await db.Policeler.AsNoTracking()
            .Select(p => new { p.Id, p.UrunId, p.Durum, p.Prim, p.BitisTarihi })
            .ToListAsync();
        var odemeler = await db.Odemeler.AsNoTracking()
            .Where(o => o.Police.Durum == PoliceDurumu.Bagli)
            .Select(o => new { o.PoliceId, o.Tutar, o.OdendiMi })
            .ToListAsync();
        var hasarlar = await db.Hasarlar.AsNoTracking()
            .Where(h => h.Durum != HasarDurumu.Reddedildi)
            .Select(h => new { h.PoliceId, h.Tutar })
            .ToListAsync();

        var policeUrun = policeler.ToDictionary(p => p.Id, p => p.UrunId);

        UrunRaporSatiri Olustur(int? urunId, string kod, string ad, string tur)
        {
            var pList = policeler.Where(p => p.UrunId == urunId).ToList();
            var baglilar = pList.Where(p => p.Durum == PoliceDurumu.Bagli).ToList();
            var bagliIdler = baglilar.Select(p => p.Id).ToHashSet();
            var hasarList = hasarlar.Where(h => policeUrun.GetValueOrDefault(h.PoliceId) == urunId).ToList();

            return new UrunRaporSatiri
            {
                UrunId = urunId ?? 0,
                UrunKodu = kod,
                UrunAdi = ad,
                UrunTuru = tur,
                PoliceSayisi = pList.Count,
                AktifPolice = baglilar.Count(p => p.BitisTarihi.Date >= today),
                Prim = baglilar.Sum(p => p.Prim),
                Tahsilat = odemeler.Where(o => o.OdendiMi && bagliIdler.Contains(o.PoliceId)).Sum(o => o.Tutar),
                Hasar = hasarList.Sum(h => h.Tutar),
                HasarSayisi = hasarList.Count
            };
        }

        var satirlar = urunler
            .Select(u => Olustur(u.Id, u.Kod, u.Ad, UrunService.TurMetni(u.Tur)))
            .ToList();

        if (policeler.Any(p => p.UrunId == null))
            satirlar.Add(Olustur(null, "—", "Ürün tanımlı değil", "—"));

        return satirlar
            .OrderByDescending(s => s.Prim)
            .ThenBy(s => s.UrunAdi)
            .ToList();
    }
}
