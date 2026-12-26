using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Helpers;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class HasarService
{
    public async Task<List<HasarSatiri>> AraAsync(string? metin, string? durumFiltresi = null)
    {
        using var db = new AppDbContext();
        var liste = await db.Hasarlar.AsNoTracking()
            .Include(h => h.Police).ThenInclude(p => p.Musteri)
            .Include(h => h.PoliceTeminati)
            .OrderByDescending(h => h.HasarTarihi)
            .ToListAsync();

        var kelimeler = AramaYardimcisi.KelimelereBol(metin);
        if (kelimeler.Length > 0)
        {
            liste = liste.Where(h => AramaYardimcisi.TumKelimelerEslesiyor(
                kelimeler, h.Police.PoliceNo, h.Police.Musteri.Ad, h.Police.Musteri.Soyad,
                h.Police.Musteri.AdSoyad, h.Police.Musteri.TcKimlikNo,
                h.PoliceTeminati?.TeminatAdi, h.Aciklama)).ToList();
        }

        var satirlar = liste.Select(h => new HasarSatiri
        {
            Id = h.Id,
            PoliceNo = h.Police.PoliceNo,
            MusteriAdSoyad = h.Police.Musteri.AdSoyad,
            TeminatAdi = h.PoliceTeminati?.TeminatAdi ?? "—",
            HasarTarihi = h.HasarTarihi,
            Aciklama = h.Aciklama,
            Tutar = h.Tutar,
            Durum = DurumMetni(h.Durum),
            DurumKodu = h.Durum
        }).ToList();

        if (!string.IsNullOrWhiteSpace(durumFiltresi) && durumFiltresi != "Tümü")
            satirlar = satirlar.Where(s => s.Durum == durumFiltresi).ToList();

        return satirlar;
    }

    public async Task<Hasar?> GetirAsync(int id)
    {
        using var db = new AppDbContext();
        return await db.Hasarlar.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);
    }

    public async Task<List<TeminatSecenegi>> TeminatSecenekleriAsync(int policeId, int haricHasarId = 0, int? dahilTeminatId = null)
    {
        using var db = new AppDbContext();
        var teminatlar = await db.PoliceTeminatlari.AsNoTracking()
            .Where(t => t.PoliceId == policeId && (t.Aktif || t.Id == dahilTeminatId))
            .OrderByDescending(t => t.Aktif)
            .ThenBy(t => t.TeminatAdi)
            .ToListAsync();

        var kullanimlar = await db.Hasarlar.AsNoTracking()
            .Where(h => h.PoliceId == policeId
                     && h.PoliceTeminatiId != null
                     && h.Id != haricHasarId
                     && h.Durum != HasarDurumu.Reddedildi)
            .Select(h => new { TeminatId = h.PoliceTeminatiId!.Value, h.Tutar })
            .ToListAsync();

        var kullanim = kullanimlar
            .GroupBy(x => x.TeminatId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Tutar));

        return teminatlar.Select(t => new TeminatSecenegi
        {
            Id = t.Id,
            Gorunum = $"{t.TeminatAdi}  ·  {(t.Limit == null ? "Limitsiz" : $"{t.Limit:N2} ₺")}{(t.Aktif ? "" : " (çıkarıldı)")}",
            Limit = t.Limit,
            Kullanilan = kullanim.GetValueOrDefault(t.Id),
            BeklemeSuresiGun = t.BeklemeSuresiGun,
            EklenmeTarihi = t.EklenmeTarihi
        }).ToList();
    }

    public async Task<Sonuc> EkleAsync(Hasar h)
    {
        h.Aciklama = h.Aciklama.Trim();
        h.Durum = HasarDurumu.Beklemede;
        using var db = new AppDbContext();

        var hata = await DogrulaAsync(db, h, yeni: true);
        if (hata != null) return Sonuc.Hata(hata);

        db.Hasarlar.Add(h);
        await db.SaveChangesAsync();
        return Sonuc.Ok("Hasar kaydı eklendi.");
    }

    public async Task<Sonuc> GuncelleAsync(Hasar h)
    {
        h.Aciklama = h.Aciklama.Trim();
        using var db = new AppDbContext();

        var mevcut = await db.Hasarlar.FirstOrDefaultAsync(x => x.Id == h.Id);
        if (mevcut == null) return Sonuc.Hata("Hasar kaydı bulunamadı.");
        if (mevcut.Durum == HasarDurumu.Odendi)
            return Sonuc.Hata("Ödenmiş hasar kaydı değiştirilemez.");

        h.PoliceId = mevcut.PoliceId;   // poliçe değiştirilemez
        var hata = await DogrulaAsync(db, h, yeni: false, eskiTeminatId: mevcut.PoliceTeminatiId);
        if (hata != null) return Sonuc.Hata(hata);

        mevcut.HasarTarihi = h.HasarTarihi;
        mevcut.Aciklama = h.Aciklama;
        mevcut.Tutar = h.Tutar;
        mevcut.Durum = h.Durum;
        mevcut.PoliceTeminatiId = h.PoliceTeminatiId;

        await db.SaveChangesAsync();
        return Sonuc.Ok("Hasar kaydı güncellendi.");
    }

    public static string DurumMetni(HasarDurumu d) => d switch
    {
        HasarDurumu.Beklemede => "Beklemede",
        HasarDurumu.Onaylandi => "Onaylandı",
        HasarDurumu.Reddedildi => "Reddedildi",
        _ => "Ödendi"
    };

    private static async Task<string?> DogrulaAsync(AppDbContext db, Hasar h, bool yeni, int? eskiTeminatId = null)
    {
        if (string.IsNullOrWhiteSpace(h.Aciklama)) return "Açıklama boş olamaz.";
        if (h.Tutar <= 0) return "Tutar 0'dan büyük olmalı.";
        if (h.HasarTarihi.Date > DateTime.Today) return "Hasar tarihi gelecekte olamaz.";

        var police = await db.Policeler.AsNoTracking().FirstOrDefaultAsync(p => p.Id == h.PoliceId);
        if (police == null) return "Poliçe bulunamadı.";

        // İptal kontrolü yalnızca yeni kayıtta: önceden açılmış hasar, poliçe iptal olsa da işlenebilir
        if (yeni && police.Durum == PoliceDurumu.Iptal)
            return "İptal edilmiş poliçeye hasar eklenemez.";
        if (yeni && police.Durum == PoliceDurumu.Teklif)
            return "Teklif durumundaki poliçeye hasar eklenemez.";

        if (h.HasarTarihi.Date < police.BaslangicTarihi.Date || h.HasarTarihi.Date > police.BitisTarihi.Date)
            return $"Hasar tarihi poliçe dönemi içinde olmalı ({police.BaslangicTarihi:dd.MM.yyyy} – {police.BitisTarihi:dd.MM.yyyy}).";

        if (!h.PoliceTeminatiId.HasValue) return null;

        var teminat = await db.PoliceTeminatlari.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == h.PoliceTeminatiId.Value);
        if (teminat == null) return "Seçilen teminat bulunamadı.";
        if (teminat.PoliceId != h.PoliceId) return "Seçilen teminat bu poliçeye ait değil.";
        if (!teminat.Aktif && h.PoliceTeminatiId != eskiTeminatId)
            return "Seçilen teminat poliçeden çıkarılmış; hasar bu teminata bağlanamaz.";

        if (h.HasarTarihi.Date < teminat.EklenmeTarihi.Date)
            return $"Hasar tarihi teminatın başlangıç tarihinden ({teminat.EklenmeTarihi:dd.MM.yyyy}) önce olamaz.";
        if (teminat.CikarilmaTarihi.HasValue && h.HasarTarihi.Date > teminat.CikarilmaTarihi.Value.Date)
            return $"Hasar tarihi teminatın çıkarıldığı tarihten ({teminat.CikarilmaTarihi.Value:dd.MM.yyyy}) sonra olamaz.";

        if (teminat.BeklemeSuresiGun > 0)
        {
            var uygunTarih = teminat.EklenmeTarihi.Date.AddDays(teminat.BeklemeSuresiGun);
            if (h.HasarTarihi.Date < uygunTarih)
                return $"Bu teminat için {teminat.BeklemeSuresiGun} günlük bekleme süresi dolmamış (uygun tarih: {uygunTarih:dd.MM.yyyy}).";
        }

        if (teminat.Limit.HasValue)
        {
            var digerTutarlar = await db.Hasarlar.AsNoTracking()
                .Where(x => x.PoliceTeminatiId == teminat.Id && x.Id != h.Id && x.Durum != HasarDurumu.Reddedildi)
                .Select(x => x.Tutar)
                .ToListAsync();
            decimal digerToplam = digerTutarlar.Sum();
            decimal yeniTutar = h.Durum == HasarDurumu.Reddedildi ? 0m : h.Tutar;
            if (digerToplam + yeniTutar > teminat.Limit.Value)
            {
                decimal kalan = Math.Max(0m, teminat.Limit.Value - digerToplam);
                return $"Teminat limiti aşılıyor. Limit: {teminat.Limit.Value:N2} ₺, kullanılabilir: {kalan:N2} ₺.";
            }
        }

        return null;
    }
}
