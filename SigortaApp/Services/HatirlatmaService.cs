using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Helpers;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class HatirlatmaService
{
    private readonly AyarService _ayar = new();

    public async Task<List<HatirlatmaSatiri>> AraAsync(string? metin, string? turFiltresi = null)
    {
        using var db = new AppDbContext();
        var bugun = DateTime.Today;
        int gun = await _ayar.HatirlatmaGunuAsync();
        var sonTarih = bugun.AddDays(gun);
        var liste = new List<HatirlatmaSatiri>();

        var policeler = await db.Policeler.AsNoTracking()
            .Include(p => p.Musteri)
            .Where(p => p.Durum == PoliceDurumu.Bagli
                     && p.BitisTarihi >= bugun.AddDays(-30)
                     && p.BitisTarihi < sonTarih.AddDays(1))
            .ToListAsync();

        foreach (var p in policeler)
        {
            liste.Add(new HatirlatmaSatiri
            {
                Id = p.Id,
                PoliceId = p.Id,
                Tur = "Poliçe Yenileme",
                Baslik = $"{p.PoliceNo} poliçesi yenilenecek",
                MusteriAdSoyad = p.Musteri.AdSoyad,
                Aciklama = $"{p.Musteri.AdSoyad} · Bitiş: {p.BitisTarihi:dd.MM.yyyy}",
                Tarih = p.BitisTarihi,
                KalanGun = (p.BitisTarihi.Date - bugun).Days
            });
        }

        var taksitler = await db.Odemeler.AsNoTracking()
            .Include(o => o.Police).ThenInclude(p => p.Musteri)
            .Where(o => !o.OdendiMi
                     && o.Police.Durum == PoliceDurumu.Bagli
                     && o.VadeTarihi < bugun.AddDays(8))
            .ToListAsync();

        foreach (var o in taksitler)
        {
            liste.Add(new HatirlatmaSatiri
            {
                Id = o.Id,
                PoliceId = o.PoliceId,
                Tur = "Taksit",
                Baslik = $"{o.TaksitNo}. taksit vadesi ({o.Tutar:N2} ₺)",
                MusteriAdSoyad = o.Police.Musteri.AdSoyad,
                Aciklama = $"{o.Police.PoliceNo} · {o.Police.Musteri.AdSoyad}",
                Tarih = o.VadeTarihi,
                KalanGun = (o.VadeTarihi.Date - bugun).Days
            });
        }

        var provizyonlar = await db.Provizyonlar.AsNoTracking()
            .Include(p => p.Police).ThenInclude(p => p.Musteri)
            .Where(p => p.Police.Durum == PoliceDurumu.Bagli
                     && (p.Durum == ProvizyonDurumu.Beklemede
                         || (p.Durum == ProvizyonDurumu.Onaylandi
                             && p.GecerlilikBitis >= bugun
                             && p.GecerlilikBitis < bugun.AddDays(8))))
            .ToListAsync();

        foreach (var p in provizyonlar)
        {
            bool beklemede = p.Durum == ProvizyonDurumu.Beklemede;
            liste.Add(new HatirlatmaSatiri
            {
                Id = p.Id,
                PoliceId = p.PoliceId,
                Tur = "Provizyon",
                Baslik = beklemede
                    ? $"{p.ProvizyonNo} onay bekliyor"
                    : $"{p.ProvizyonNo} provizyonunun geçerliliği doluyor",
                MusteriAdSoyad = p.Police.Musteri.AdSoyad,
                Aciklama = $"{p.Police.PoliceNo} · {p.Police.Musteri.AdSoyad}",
                Tarih = beklemede ? p.TalepTarihi : p.GecerlilikBitis,
                KalanGun = beklemede ? 0 : (p.GecerlilikBitis.Date - bugun).Days
            });
        }

        var kelimeler = AramaYardimcisi.KelimelereBol(metin);
        if (kelimeler.Length > 0)
        {
            liste = liste.Where(s => AramaYardimcisi.TumKelimelerEslesiyor(
                kelimeler, s.Baslik, s.Aciklama, s.MusteriAdSoyad)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(turFiltresi) && turFiltresi != "Tümü")
            liste = liste.Where(s => s.Tur == turFiltresi).ToList();

        return liste.OrderBy(s => s.KalanGun).ThenBy(s => s.Tur).ThenBy(s => s.Tarih).ToList();
    }
}
