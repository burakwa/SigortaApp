using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Helpers;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class ProvizyonService
{
    public async Task<List<ProvizyonSatiri>> AraAsync(string? metin, string? durumFiltresi = null)
    {
        using var db = new AppDbContext();
        var liste = await db.Provizyonlar.AsNoTracking()
            .Include(p => p.Police).ThenInclude(p => p.Musteri)
            .Include(p => p.PoliceTeminati)
            .Include(p => p.Kurum)
            .OrderByDescending(p => p.TalepTarihi).ThenByDescending(p => p.Id)
            .ToListAsync();

        var kelimeler = AramaYardimcisi.KelimelereBol(metin);
        if (kelimeler.Length > 0)
        {
            liste = liste.Where(p => AramaYardimcisi.TumKelimelerEslesiyor(
                kelimeler, p.ProvizyonNo, p.Police.PoliceNo, p.Police.Musteri.Ad,
                p.Police.Musteri.Soyad, p.Police.Musteri.AdSoyad, p.Police.Musteri.TcKimlikNo,
                p.PoliceTeminati.TeminatAdi, p.Aciklama, p.Kurum?.Ad)).ToList();
        }

        var satirlar = liste.Select(p => new ProvizyonSatiri
        {
            Id = p.Id,
            ProvizyonNo = p.ProvizyonNo,
            PoliceId = p.PoliceId,
            PoliceNo = p.Police.PoliceNo,
            MusteriAdSoyad = p.Police.Musteri.AdSoyad,
            TeminatAdi = p.PoliceTeminati.TeminatAdi,
            KurumAdi = p.Kurum?.Ad ?? "—",
            TalepTarihi = p.TalepTarihi,
            GecerlilikBitis = p.GecerlilikBitis,
            TahminiTutar = p.TahminiTutar,
            OnaylananTutar = p.OnaylananTutar,
            Durum = DurumMetni(p.Durum),
            DurumKodu = p.Durum,
            Aciklama = p.Aciklama
        }).ToList();

        if (!string.IsNullOrWhiteSpace(durumFiltresi) && durumFiltresi != "Tümü")
            satirlar = satirlar.Where(s => s.Durum == durumFiltresi).ToList();

        return satirlar;
    }

    public async Task<Provizyon?> GetirAsync(int id)
    {
        using var db = new AppDbContext();
        return await db.Provizyonlar.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<string> YeniProvizyonNoAsync()
    {
        using var db = new AppDbContext();
        return await YeniProvizyonNoAsync(db);
    }

    public async Task<List<PoliceSecenegi>> PoliceSecenekleriGetirAsync()
    {
        using var db = new AppDbContext();
        var bugun = DateTime.Today;
        var liste = await db.Policeler.AsNoTracking()
            .Include(p => p.Musteri)
            .Where(p => p.Durum == PoliceDurumu.Bagli && p.BitisTarihi >= bugun)
            .OrderByDescending(p => p.BaslangicTarihi)
            .ToListAsync();

        return liste.Select(p => new PoliceSecenegi
        {
            Id = p.Id,
            Gorunum = $"{p.PoliceNo}  ·  {p.Musteri.AdSoyad}",
            Baslangic = p.BaslangicTarihi,
            Bitis = p.BitisTarihi
        }).ToList();
    }

    public async Task<List<TeminatSecenegi>> TeminatSecenekleriAsync(int policeId, int haricProvizyonId = 0, int? dahilTeminatId = null)
    {
        using var db = new AppDbContext();
        var teminatlar = await db.PoliceTeminatlari.AsNoTracking()
            .Where(t => t.PoliceId == policeId && (t.Aktif || t.Id == dahilTeminatId))
            .OrderByDescending(t => t.Aktif)
            .ThenBy(t => t.TeminatAdi)
            .ToListAsync();

        var hasarTutarlari = await db.Hasarlar.AsNoTracking()
            .Where(h => h.PoliceId == policeId
                     && h.PoliceTeminatiId != null
                     && h.Durum != HasarDurumu.Reddedildi)
            .Select(h => new { TeminatId = h.PoliceTeminatiId!.Value, h.Tutar })
            .ToListAsync();

        var provizyonTutarlari = await db.Provizyonlar.AsNoTracking()
            .Where(p => p.PoliceId == policeId
                     && p.Id != haricProvizyonId
                     && p.Durum == ProvizyonDurumu.Onaylandi
                     && p.OnaylananTutar != null)
            .Select(p => new { p.PoliceTeminatiId, Tutar = p.OnaylananTutar!.Value })
            .ToListAsync();

        var kullanim = new Dictionary<int, decimal>();
        foreach (var h in hasarTutarlari)
            kullanim[h.TeminatId] = kullanim.GetValueOrDefault(h.TeminatId) + h.Tutar;
        foreach (var p in provizyonTutarlari)
            kullanim[p.PoliceTeminatiId] = kullanim.GetValueOrDefault(p.PoliceTeminatiId) + p.Tutar;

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

    public async Task<Sonuc> EkleAsync(Provizyon p)
    {
        p.Aciklama = (p.Aciklama ?? "").Trim();
        p.Durum = ProvizyonDurumu.Beklemede;
        p.OnaylananTutar = null;

        using var db = new AppDbContext();
        var hata = await DogrulaAsync(db, p, yeni: true);
        if (hata != null) return Sonuc.Hata(hata);

        p.ProvizyonNo = await YeniProvizyonNoAsync(db);
        db.Provizyonlar.Add(p);
        await db.SaveChangesAsync();
        return Sonuc.Ok("Provizyon talebi oluşturuldu.");
    }

    public async Task<Sonuc> GuncelleAsync(Provizyon p)
    {
        p.Aciklama = (p.Aciklama ?? "").Trim();
        using var db = new AppDbContext();

        var mevcut = await db.Provizyonlar.FirstOrDefaultAsync(x => x.Id == p.Id);
        if (mevcut == null) return Sonuc.Hata("Provizyon kaydı bulunamadı.");
        if (mevcut.Durum != ProvizyonDurumu.Beklemede)
            return Sonuc.Hata("Sonuçlanmış provizyon kaydı değiştirilemez.");

        p.PoliceId = mevcut.PoliceId;
        p.ProvizyonNo = mevcut.ProvizyonNo;

        var hata = await DogrulaAsync(db, p, yeni: false,
            eskiTeminatId: mevcut.PoliceTeminatiId, eskiKurumId: mevcut.KurumId);
        if (hata != null) return Sonuc.Hata(hata);

        mevcut.PoliceTeminatiId = p.PoliceTeminatiId;
        mevcut.KurumId = p.KurumId;
        mevcut.TalepTarihi = p.TalepTarihi;
        mevcut.GecerlilikBitis = p.GecerlilikBitis;
        mevcut.TahminiTutar = p.TahminiTutar;
        mevcut.Aciklama = p.Aciklama;
        mevcut.Durum = p.Durum;
        mevcut.OnaylananTutar = p.Durum == ProvizyonDurumu.Onaylandi ? p.OnaylananTutar : null;

        await db.SaveChangesAsync();
        return Sonuc.Ok("Provizyon kaydı güncellendi.");
    }

    public async Task<Sonuc> SilAsync(int id)
    {
        using var db = new AppDbContext();
        var mevcut = await db.Provizyonlar.FirstOrDefaultAsync(p => p.Id == id);
        if (mevcut == null) return Sonuc.Hata("Provizyon kaydı bulunamadı.");
        if (mevcut.Durum != ProvizyonDurumu.Beklemede)
            return Sonuc.Hata("Yalnızca beklemede olan provizyon kayıtları silinebilir.");

        db.Provizyonlar.Remove(mevcut);
        await db.SaveChangesAsync();
        return Sonuc.Ok("Provizyon kaydı silindi.");
    }

    public static string DurumMetni(ProvizyonDurumu d) => d switch
    {
        ProvizyonDurumu.Beklemede => "Beklemede",
        ProvizyonDurumu.Onaylandi => "Onaylandı",
        _ => "Reddedildi"
    };

    private static async Task<string> YeniProvizyonNoAsync(AppDbContext db)
    {
        string onek = $"PRV-{DateTime.Today.Year}-";
        var mevcutlar = await db.Provizyonlar.IgnoreQueryFilters().AsNoTracking()
            .Where(p => p.ProvizyonNo.StartsWith(onek))
            .Select(p => p.ProvizyonNo)
            .ToListAsync();

        int max = 0;
        foreach (var no in mevcutlar)
        {
            if (no.Length > onek.Length && int.TryParse(no[onek.Length..], out int sira) && sira > max)
                max = sira;
        }
        return $"{onek}{max + 1:D5}";
    }

    private static async Task<string?> DogrulaAsync(AppDbContext db, Provizyon p, bool yeni,
        int? eskiTeminatId = null, int? eskiKurumId = null)
    {
        if (string.IsNullOrWhiteSpace(p.Aciklama)) return "Açıklama boş olamaz.";
        if (p.TalepTarihi.Date > DateTime.Today) return "Talep tarihi gelecekte olamaz.";
        if (p.GecerlilikBitis.Date < p.TalepTarihi.Date)
            return "Geçerlilik bitiş tarihi talep tarihinden önce olamaz.";
        if (p.TahminiTutar <= 0m) return "Tahmini tutar 0'dan büyük olmalı.";

        var police = await db.Policeler.AsNoTracking().FirstOrDefaultAsync(x => x.Id == p.PoliceId);
        if (police == null) return "Poliçe bulunamadı.";

        if (yeni)
        {
            if (police.Durum != PoliceDurumu.Bagli)
                return "Yalnızca bağlı (aktif) poliçeler için provizyon oluşturulabilir.";
            if (police.BitisTarihi.Date < DateTime.Today)
                return "Süresi dolmuş poliçe için yeni provizyon oluşturulamaz.";
        }

        if (p.TalepTarihi.Date < police.BaslangicTarihi.Date || p.TalepTarihi.Date > police.BitisTarihi.Date)
            return $"Talep tarihi poliçe dönemi içinde olmalı ({police.BaslangicTarihi:dd.MM.yyyy} – {police.BitisTarihi:dd.MM.yyyy}).";

        if (p.Durum == ProvizyonDurumu.Onaylandi)
        {
            if (!p.OnaylananTutar.HasValue || p.OnaylananTutar.Value <= 0m)
                return "Onaylanan tutar 0'dan büyük olmalı.";
            if (p.OnaylananTutar.Value > p.TahminiTutar)
                return "Onaylanan tutar tahmini tutardan büyük olamaz.";
        }

        if (p.PoliceTeminatiId <= 0) return "Teminat seçmelisin.";
        var teminat = await db.PoliceTeminatlari.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == p.PoliceTeminatiId);
        if (teminat == null) return "Seçilen teminat bulunamadı.";
        if (teminat.PoliceId != p.PoliceId) return "Seçilen teminat bu poliçeye ait değil.";
        if (!teminat.Aktif && p.PoliceTeminatiId != eskiTeminatId)
            return "Seçilen teminat poliçeden çıkarılmış; provizyon bu teminata bağlanamaz.";

        if (p.TalepTarihi.Date < teminat.EklenmeTarihi.Date)
            return $"Talep tarihi teminatın başlangıç tarihinden ({teminat.EklenmeTarihi:dd.MM.yyyy}) önce olamaz.";
        if (teminat.CikarilmaTarihi.HasValue && p.TalepTarihi.Date > teminat.CikarilmaTarihi.Value.Date)
            return $"Talep tarihi teminatın çıkarıldığı tarihten ({teminat.CikarilmaTarihi.Value:dd.MM.yyyy}) sonra olamaz.";

        if (teminat.BeklemeSuresiGun > 0)
        {
            var uygunTarih = teminat.EklenmeTarihi.Date.AddDays(teminat.BeklemeSuresiGun);
            if (p.TalepTarihi.Date < uygunTarih)
                return $"Bu teminat için {teminat.BeklemeSuresiGun} günlük bekleme süresi dolmamış (uygun tarih: {uygunTarih:dd.MM.yyyy}).";
        }

        if (teminat.Limit.HasValue)
        {
            var hasarTutarlari = await db.Hasarlar.AsNoTracking()
                .Where(x => x.PoliceTeminatiId == teminat.Id && x.Durum != HasarDurumu.Reddedildi)
                .Select(x => x.Tutar)
                .ToListAsync();

            var provizyonTutarlari = await db.Provizyonlar.AsNoTracking()
                .Where(x => x.PoliceTeminatiId == teminat.Id
                         && x.Id != p.Id
                         && x.Durum == ProvizyonDurumu.Onaylandi
                         && x.OnaylananTutar != null)
                .Select(x => x.OnaylananTutar!.Value)
                .ToListAsync();

            decimal kullanilan = hasarTutarlari.Sum() + provizyonTutarlari.Sum();
            decimal yeniTutar = p.Durum switch
            {
                ProvizyonDurumu.Onaylandi => p.OnaylananTutar ?? 0m,
                ProvizyonDurumu.Beklemede => p.TahminiTutar,
                _ => 0m
            };

            if (kullanilan + yeniTutar > teminat.Limit.Value)
            {
                decimal kalan = Math.Max(0m, teminat.Limit.Value - kullanilan);
                return $"Teminat limiti aşılıyor. Limit: {teminat.Limit.Value:N2} ₺, kullanılabilir: {kalan:N2} ₺.";
            }
        }

        if (p.KurumId.HasValue)
        {
            var kurum = await db.Kurumlar.AsNoTracking().FirstOrDefaultAsync(k => k.Id == p.KurumId.Value);
            if (kurum == null) return "Seçilen kurum bulunamadı.";
            if (p.KurumId != eskiKurumId)
            {
                if (!kurum.Aktif) return "Seçilen kurum pasif durumda.";
                if (kurum.SozlesmeBitis.HasValue && kurum.SozlesmeBitis.Value.Date < DateTime.Today)
                    return "Seçilen kurumun sözleşme süresi dolmuş.";
            }
        }

        return null;
    }
}
