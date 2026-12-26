using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class TarifeService
{
    public async Task<PrimHesabi> PrimOnerAsync(int urunId, DateTime dogumTarihi, TarifeGrubu grup, DateTime baslangicTarihi)
    {
        using var db = new AppDbContext();
        int yas = YasHesapla(dogumTarihi, baslangicTarihi);

        var tarife = await db.Tarifeler.AsNoTracking()
            .Where(t => t.UrunId == urunId
                     && t.Grup == grup
                     && t.YasMin <= yas && t.YasMax >= yas
                     && t.GecerliBaslangic <= baslangicTarihi
                     && (t.GecerliBitis == null || t.GecerliBitis >= baslangicTarihi))
            .OrderByDescending(t => t.GecerliBaslangic)
            .FirstOrDefaultAsync();

        if (tarife == null)
        {
            var vergi = await VergiHesaplaAsync(db, urunId, 0m, baslangicTarihi);
            return new PrimHesabi
            {
                NetPrim = 0,
                VergiTutari = 0,
                ToplamPrim = 0,
                VergiOrani = vergi.VergiOrani,
                VergiDetayi = vergi.VergiDetayi,
                TarifeBulundu = false
            };
        }

        var vergiHesabi = await VergiHesaplaAsync(db, urunId, tarife.YillikPrim, baslangicTarihi);
        return new PrimHesabi
        {
            NetPrim = tarife.YillikPrim,
            VergiTutari = vergiHesabi.VergiTutari,
            ToplamPrim = tarife.YillikPrim + vergiHesabi.VergiTutari,
            VergiOrani = vergiHesabi.VergiOrani,
            VergiDetayi = vergiHesabi.VergiDetayi,
            TarifeBulundu = true
        };
    }

    public async Task<PrimHesabi> VergiHesaplaAsync(int urunId, decimal netPrim, DateTime tarih)
    {
        using var db = new AppDbContext();
        return await VergiHesaplaAsync(db, urunId, netPrim, tarih);
    }

    private static async Task<PrimHesabi> VergiHesaplaAsync(AppDbContext db, int urunId, decimal netPrim, DateTime tarih)
    {
        var vergiler = await db.Vergiler.AsNoTracking()
            .Where(v => v.Aktif
                     && (v.UrunId == null || v.UrunId == urunId)
                     && v.GecerliBaslangic <= tarih)
            .OrderBy(v => v.Ad)
            .ToListAsync();

        decimal oranToplam = vergiler.Sum(v => v.Oran);
        decimal vergiTutari = Math.Round(netPrim * oranToplam / 100m, 2, MidpointRounding.AwayFromZero);
        string detay = vergiler.Count == 0
            ? "Vergi tanımlı değil"
            : string.Join(" + ", vergiler.Select(v => $"{v.Ad} %{v.Oran:0.##}"));

        return new PrimHesabi
        {
            NetPrim = netPrim,
            VergiTutari = vergiTutari,
            ToplamPrim = netPrim + vergiTutari,
            VergiOrani = oranToplam,
            VergiDetayi = detay,
            TarifeBulundu = true
        };
    }

    private static int YasHesapla(DateTime dogum, DateTime tarih)
    {
        int yas = tarih.Year - dogum.Year;
        if (dogum.Date > tarih.AddYears(-yas)) yas--;
        return Math.Max(0, yas);
    }

    // ---------- Tarife tanımları ----------

    public async Task<List<TarifeGorunum>> TarifeListeleAsync()
    {
        using var db = new AppDbContext();
        var liste = await db.Tarifeler.AsNoTracking()
            .Include(t => t.Urun)
            .OrderBy(t => t.Urun.Ad).ThenBy(t => t.Grup).ThenBy(t => t.YasMin)
            .ToListAsync();

        return liste.Select(t => new TarifeGorunum
        {
            Id = t.Id,
            UrunId = t.UrunId,
            UrunAdi = t.Urun.Ad,
            Grup = t.Grup switch
            {
                TarifeGrubu.Bireysel => "Bireysel",
                TarifeGrubu.Aile => "Aile",
                _ => "Kurumsal"
            },
            YasAraligi = $"{t.YasMin} - {t.YasMax}",
            YillikPrim = t.YillikPrim,
            GecerliBaslangic = t.GecerliBaslangic,
            GecerliBitis = t.GecerliBitis,
            Gecerlilik = t.GecerliBitis == null
                ? $"{t.GecerliBaslangic:dd.MM.yyyy} → Süresiz"
                : $"{t.GecerliBaslangic:dd.MM.yyyy} → {t.GecerliBitis:dd.MM.yyyy}"
        }).ToList();
    }

    public async Task<TarifeSatiri?> TarifeGetirAsync(int id)
    {
        using var db = new AppDbContext();
        return await db.Tarifeler.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Sonuc> TarifeKaydetAsync(TarifeSatiri t)
    {
        if (t.UrunId <= 0) return Sonuc.Hata("Ürün seçmelisin.");
        if (t.YasMin < 0 || t.YasMax < t.YasMin) return Sonuc.Hata("Yaş aralığı geçersiz.");
        if (t.YasMax > 120) return Sonuc.Hata("Yaş üst sınırı 120'den fazla olamaz.");
        if (t.YillikPrim <= 0) return Sonuc.Hata("Yıllık prim 0'dan büyük olmalı.");
        if (t.GecerliBitis.HasValue && t.GecerliBitis.Value.Date < t.GecerliBaslangic.Date)
            return Sonuc.Hata("Geçerlilik bitiş tarihi başlangıçtan önce olamaz.");

        using var db = new AppDbContext();
        if (!await db.Urunler.AnyAsync(u => u.Id == t.UrunId))
            return Sonuc.Hata("Ürün bulunamadı.");

        bool cakisma = await db.Tarifeler.AnyAsync(x =>
            x.Id != t.Id && x.UrunId == t.UrunId && x.Grup == t.Grup
            && x.YasMin <= t.YasMax && x.YasMax >= t.YasMin
            && (t.GecerliBitis == null || x.GecerliBaslangic <= t.GecerliBitis.Value)
            && (x.GecerliBitis == null || x.GecerliBitis >= t.GecerliBaslangic));
        if (cakisma)
            return Sonuc.Hata("Bu ürün ve grup için seçilen yaş aralığı ve geçerlilik dönemi başka bir tarife satırıyla çakışıyor.");

        if (t.Id == 0)
        {
            db.Tarifeler.Add(t);
            await db.SaveChangesAsync();
            return Sonuc.Ok("Tarife satırı eklendi.");
        }

        var mevcut = await db.Tarifeler.FirstOrDefaultAsync(x => x.Id == t.Id);
        if (mevcut == null) return Sonuc.Hata("Tarife satırı bulunamadı.");

        mevcut.UrunId = t.UrunId;
        mevcut.Grup = t.Grup;
        mevcut.YasMin = t.YasMin;
        mevcut.YasMax = t.YasMax;
        mevcut.YillikPrim = t.YillikPrim;
        mevcut.GecerliBaslangic = t.GecerliBaslangic;
        mevcut.GecerliBitis = t.GecerliBitis;
        await db.SaveChangesAsync();
        return Sonuc.Ok("Tarife satırı güncellendi.");
    }

    public async Task<Sonuc> TarifeSilAsync(int id)
    {
        using var db = new AppDbContext();
        var t = await db.Tarifeler.FirstOrDefaultAsync(x => x.Id == id);
        if (t == null) return Sonuc.Hata("Tarife satırı bulunamadı.");
        db.Tarifeler.Remove(t);
        await db.SaveChangesAsync();
        return Sonuc.Ok("Tarife satırı silindi.");
    }

    // ---------- Vergi tanımları ----------

    public async Task<List<VergiGorunum>> VergiListeleAsync()
    {
        using var db = new AppDbContext();
        var urunler = await db.Urunler.AsNoTracking().ToDictionaryAsync(u => u.Id, u => u.Ad);
        var liste = await db.Vergiler.AsNoTracking().OrderBy(v => v.Ad).ToListAsync();

        return liste.Select(v => new VergiGorunum
        {
            Id = v.Id,
            Ad = v.Ad,
            Oran = v.Oran,
            Kapsam = v.UrunId == null ? "Tüm ürünler" : (urunler.TryGetValue(v.UrunId.Value, out var ad) ? ad : "—"),
            Aktif = v.Aktif,
            Durum = v.Aktif ? "Aktif" : "Pasif"
        }).ToList();
    }

    public async Task<VergiParametresi?> VergiGetirAsync(int id)
    {
        using var db = new AppDbContext();
        return await db.Vergiler.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<Sonuc> VergiKaydetAsync(VergiParametresi v)
    {
        if (string.IsNullOrWhiteSpace(v.Ad)) return Sonuc.Hata("Vergi adı boş olamaz.");
        if (v.Oran < 0 || v.Oran > 100) return Sonuc.Hata("Oran 0 ile 100 arasında olmalı.");

        using var db = new AppDbContext();
        if (v.UrunId.HasValue && !await db.Urunler.AnyAsync(u => u.Id == v.UrunId.Value))
            return Sonuc.Hata("Seçilen ürün bulunamadı.");

        v.Ad = v.Ad.Trim();

        if (v.Id == 0)
        {
            db.Vergiler.Add(v);
            await db.SaveChangesAsync();
            return Sonuc.Ok("Vergi tanımı eklendi.");
        }

        var mevcut = await db.Vergiler.FirstOrDefaultAsync(x => x.Id == v.Id);
        if (mevcut == null) return Sonuc.Hata("Vergi tanımı bulunamadı.");

        mevcut.Ad = v.Ad;
        mevcut.Oran = v.Oran;
        mevcut.UrunId = v.UrunId;
        mevcut.Aktif = v.Aktif;
        mevcut.GecerliBaslangic = v.GecerliBaslangic;
        await db.SaveChangesAsync();
        return Sonuc.Ok("Vergi tanımı güncellendi.");
    }

    public async Task<Sonuc> VergiSilAsync(int id)
    {
        using var db = new AppDbContext();
        var v = await db.Vergiler.FirstOrDefaultAsync(x => x.Id == id);
        if (v == null) return Sonuc.Hata("Vergi tanımı bulunamadı.");
        db.Vergiler.Remove(v);
        await db.SaveChangesAsync();
        return Sonuc.Ok("Vergi tanımı silindi.");
    }

    // ---------- Kısa dönem oranları ----------

    public async Task<List<KisaDonemGorunum>> KisaDonemListeleAsync()
    {
        using var db = new AppDbContext();
        var liste = await db.KisaDonemOranlari.AsNoTracking().OrderBy(k => k.MaxGun).ToListAsync();
        return liste.Select(k => new KisaDonemGorunum
        {
            Id = k.Id,
            MaxGun = k.MaxGun,
            PrimOrani = k.PrimOrani
        }).ToList();
    }

    public async Task<KisaDonemOrani?> KisaDonemGetirAsync(int id)
    {
        using var db = new AppDbContext();
        return await db.KisaDonemOranlari.AsNoTracking().FirstOrDefaultAsync(k => k.Id == id);
    }

    public async Task<Sonuc> KisaDonemKaydetAsync(KisaDonemOrani k)
    {
        if (k.MaxGun <= 0) return Sonuc.Hata("Gün sayısı 0'dan büyük olmalı.");
        if (k.PrimOrani < 0 || k.PrimOrani > 100) return Sonuc.Hata("Prim oranı 0 ile 100 arasında olmalı.");

        using var db = new AppDbContext();
        if (await db.KisaDonemOranlari.AnyAsync(x => x.MaxGun == k.MaxGun && x.Id != k.Id))
            return Sonuc.Hata("Bu gün sayısı için zaten bir oran tanımlı.");

        if (k.Id == 0)
        {
            db.KisaDonemOranlari.Add(k);
            await db.SaveChangesAsync();
            return Sonuc.Ok("Kısa dönem oranı eklendi.");
        }

        var mevcut = await db.KisaDonemOranlari.FirstOrDefaultAsync(x => x.Id == k.Id);
        if (mevcut == null) return Sonuc.Hata("Kayıt bulunamadı.");
        mevcut.MaxGun = k.MaxGun;
        mevcut.PrimOrani = k.PrimOrani;
        await db.SaveChangesAsync();
        return Sonuc.Ok("Kısa dönem oranı güncellendi.");
    }

    public async Task<Sonuc> KisaDonemSilAsync(int id)
    {
        using var db = new AppDbContext();
        var k = await db.KisaDonemOranlari.FirstOrDefaultAsync(x => x.Id == id);
        if (k == null) return Sonuc.Hata("Kayıt bulunamadı.");
        db.KisaDonemOranlari.Remove(k);
        await db.SaveChangesAsync();
        return Sonuc.Ok("Kısa dönem oranı silindi.");
    }
}
