using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Helpers;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class KurumService
{
    public async Task<List<KurumSatiri>> AraAsync(string? metin, string? turFiltresi = null)
    {
        using var db = new AppDbContext();
        var q = db.Kurumlar.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(turFiltresi) && turFiltresi != "Tümü")
        {
            var turler = Enum.GetValues<KurumTuru>().Where(t => TurMetni(t) == turFiltresi).ToList();
            if (turler.Count == 0) return new List<KurumSatiri>();
            q = q.Where(x => turler.Contains(x.Tur));
        }

        var bugun = DateTime.Today;
        var liste = await q.OrderBy(x => x.Ad).ToListAsync();

        var kelimeler = AramaYardimcisi.KelimelereBol(metin);
        if (kelimeler.Length > 0)
        {
            liste = liste.Where(x => AramaYardimcisi.TumKelimelerEslesiyor(
                kelimeler, x.Ad, x.Sehir, x.Telefon, TurMetni(x.Tur))).ToList();
        }

        return liste.Select(k => new KurumSatiri
        {
            Id = k.Id,
            Ad = k.Ad,
            Tur = k.Tur,
            TurMetni = TurMetni(k.Tur),
            Sehir = k.Sehir,
            Telefon = k.Telefon,
            IndirimOrani = k.IndirimOrani,
            SozlesmeBitis = k.SozlesmeBitis,
            Aktif = k.Aktif,
            Durum = DurumMetni(k, bugun)
        }).ToList();
    }

    public async Task<Kurum?> GetirAsync(int id)
    {
        using var db = new AppDbContext();
        return await db.Kurumlar.AsNoTracking().FirstOrDefaultAsync(k => k.Id == id);
    }

    public async Task<List<Secenek>> SecenekleriGetirAsync(int dahilKurumId = 0)
    {
        using var db = new AppDbContext();
        var bugun = DateTime.Today;
        var liste = await db.Kurumlar.AsNoTracking()
            .Where(k => k.Id == dahilKurumId
                     || (k.Aktif && (!k.SozlesmeBitis.HasValue || k.SozlesmeBitis >= bugun)))
            .OrderBy(k => k.Ad)
            .ToListAsync();

        return liste.Select(k => new Secenek
        {
            Id = k.Id,
            Gorunum = $"{k.Ad} · {k.Sehir} (%{k.IndirimOrani:0.##} indirim)"
        }).ToList();
    }

    public async Task<Sonuc> EkleAsync(Kurum k)
    {
        Temizle(k);
        using var db = new AppDbContext();

        var hata = await DogrulaAsync(db, k, yeni: true);
        if (hata != null) return Sonuc.Hata(hata);

        db.Kurumlar.Add(k);
        await db.SaveChangesAsync();
        return Sonuc.Ok("Kurum eklendi.");
    }

    public async Task<Sonuc> GuncelleAsync(Kurum k)
    {
        Temizle(k);
        using var db = new AppDbContext();

        var mevcut = await db.Kurumlar.FirstOrDefaultAsync(x => x.Id == k.Id);
        if (mevcut == null) return Sonuc.Hata("Kurum bulunamadı.");

        var hata = await DogrulaAsync(db, k, yeni: false);
        if (hata != null) return Sonuc.Hata(hata);

        mevcut.Ad = k.Ad;
        mevcut.Tur = k.Tur;
        mevcut.Sehir = k.Sehir;
        mevcut.Telefon = k.Telefon;
        mevcut.IndirimOrani = k.IndirimOrani;
        mevcut.SozlesmeBaslangic = k.SozlesmeBaslangic;
        mevcut.SozlesmeBitis = k.SozlesmeBitis;
        mevcut.Aktif = k.Aktif;
        mevcut.Notlar = k.Notlar;

        await db.SaveChangesAsync();
        return Sonuc.Ok("Kurum güncellendi.");
    }

    public async Task<Sonuc> SilAsync(int id)
    {
        using var db = new AppDbContext();
        var mevcut = await db.Kurumlar.FirstOrDefaultAsync(x => x.Id == id);
        if (mevcut == null) return Sonuc.Hata("Kurum bulunamadı.");

        if (await db.Provizyonlar.IgnoreQueryFilters().AnyAsync(p => p.KurumId == id))
            return Sonuc.Hata("Bu kuruma bağlı provizyon kayıtları bulunduğu için silinemez; kurumu pasif duruma alabilirsiniz.");

        db.Kurumlar.Remove(mevcut);
        await db.SaveChangesAsync();
        return Sonuc.Ok("Kurum silindi.");
    }

    public static string TurMetni(KurumTuru tur) => tur switch
    {
        KurumTuru.Hastane => "Hastane",
        KurumTuru.TipMerkezi => "Tıp Merkezi",
        KurumTuru.Poliklinik => "Poliklinik",
        KurumTuru.Laboratuvar => "Laboratuvar",
        KurumTuru.GoruntulemeMerkezi => "Görüntüleme Merkezi",
        KurumTuru.Eczane => "Eczane",
        _ => "Diğer"
    };

    private static void Temizle(Kurum k)
    {
        k.Ad = (k.Ad ?? "").Trim();
        k.Sehir = (k.Sehir ?? "").Trim();
        k.Telefon = (k.Telefon ?? "").Trim();
        k.Notlar = string.IsNullOrWhiteSpace(k.Notlar) ? null : k.Notlar.Trim();
    }

    private static string DurumMetni(Kurum k, DateTime bugun)
    {
        if (!k.Aktif) return "Pasif";
        if (k.SozlesmeBitis.HasValue && k.SozlesmeBitis.Value.Date < bugun) return "Süresi Doldu";
        return "Aktif";
    }

    private static async Task<string?> DogrulaAsync(AppDbContext db, Kurum k, bool yeni)
    {
        if (string.IsNullOrWhiteSpace(k.Ad)) return "Kurum adı boş olamaz.";
        if (string.IsNullOrWhiteSpace(k.Sehir)) return "Şehir boş olamaz.";
        if (string.IsNullOrWhiteSpace(k.Telefon)) return "Telefon boş olamaz.";
        if (k.Telefon.Count(char.IsDigit) < 7) return "Geçerli bir telefon numarası girin.";
        if (k.IndirimOrani < 0m || k.IndirimOrani > 100m)
            return "İndirim oranı 0 ile 100 arasında olmalı.";
        if (k.SozlesmeBitis.HasValue && k.SozlesmeBitis.Value.Date <= k.SozlesmeBaslangic.Date)
            return "Sözleşme bitiş tarihi başlangıç tarihinden sonra olmalı.";

        int haricId = yeni ? 0 : k.Id;
        var digerleri = await db.Kurumlar.AsNoTracking()
            .Where(x => x.Id != haricId)
            .Select(x => new { x.Ad, x.Sehir })
            .ToListAsync();
        bool tekrar = digerleri.Any(x =>
            AramaYardimcisi.AyniMetin(x.Ad, k.Ad) && AramaYardimcisi.AyniMetin(x.Sehir, k.Sehir));
        if (tekrar) return "Aynı ad ve şehirde kayıtlı bir kurum zaten var.";

        return null;
    }
}
