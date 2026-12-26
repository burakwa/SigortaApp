using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Helpers;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class KullaniciService
{
    public const int MinimumParolaUzunlugu = 4;

    public async Task<Sonuc<Kullanici>> GirisAsync(string kullaniciAdi, string parola)
    {
        string ad = Normalize(kullaniciAdi);
        if (ad.Length == 0 || string.IsNullOrEmpty(parola))
            return Sonuc<Kullanici>.Hata("Kullanıcı adı ve parola girilmelidir.");

        using var db = new AppDbContext();
        var kullanici = await db.Kullanicilar.FirstOrDefaultAsync(k => k.KullaniciAdi == ad);
        if (kullanici == null || !ParolaHasher.Dogrula(parola, kullanici.ParolaHash, kullanici.ParolaSalt))
            return Sonuc<Kullanici>.Hata("Kullanıcı adı veya parola hatalı.");
        if (!kullanici.Aktif)
            return Sonuc<Kullanici>.Hata("Bu kullanıcı hesabı pasif durumda. Sistem yöneticinize başvurun.");

        kullanici.SonGirisTarihi = DateTime.Now;
        await db.SaveChangesAsync();
        return Sonuc<Kullanici>.Ok(kullanici);
    }

    /// <summary>Hiç kullanıcı yoksa varsayılan yönetici hesabını (admin / admin123) oluşturur.</summary>
    public static async Task VarsayilanOlusturAsync()
    {
        using var db = new AppDbContext();
        if (await db.Kullanicilar.AnyAsync()) return;

        var (hash, salt) = ParolaHasher.Olustur("admin123");
        db.Kullanicilar.Add(new Kullanici
        {
            KullaniciAdi = "admin",
            AdSoyad = "Sistem Yöneticisi",
            ParolaHash = hash,
            ParolaSalt = salt,
            Rol = KullaniciRolu.Admin,
            Aktif = true,
            OlusturmaTarihi = DateTime.Now
        });
        await db.SaveChangesAsync();
    }

    public async Task<List<Kullanici>> ListeleAsync()
    {
        using var db = new AppDbContext();
        return await db.Kullanicilar.AsNoTracking()
            .OrderByDescending(k => k.Aktif)
            .ThenBy(k => k.AdSoyad)
            .ToListAsync();
    }

    public async Task<Kullanici?> GetirAsync(int id)
    {
        using var db = new AppDbContext();
        return await db.Kullanicilar.AsNoTracking().FirstOrDefaultAsync(k => k.Id == id);
    }

    public async Task<Sonuc> EkleAsync(Kullanici k, string parola)
    {
        k.KullaniciAdi = Normalize(k.KullaniciAdi);
        k.AdSoyad = (k.AdSoyad ?? "").Trim();

        var hata = Dogrula(k, parola);
        if (hata != null) return Sonuc.Hata(hata);

        using var db = new AppDbContext();
        if (await db.Kullanicilar.AnyAsync(x => x.KullaniciAdi == k.KullaniciAdi))
            return Sonuc.Hata("Bu kullanıcı adı zaten kullanılıyor.");

        var (hash, salt) = ParolaHasher.Olustur(parola);
        k.ParolaHash = hash;
        k.ParolaSalt = salt;
        k.OlusturmaTarihi = DateTime.Now;
        k.SonGirisTarihi = null;

        db.Kullanicilar.Add(k);
        await db.SaveChangesAsync();
        return Sonuc.Ok("Kullanıcı eklendi.");
    }

    public async Task<Sonuc> GuncelleAsync(Kullanici k, string? yeniParola, int islemYapanId)
    {
        k.AdSoyad = (k.AdSoyad ?? "").Trim();
        bool parolaVar = !string.IsNullOrEmpty(yeniParola);
        if (parolaVar)
        {
            var parolaHatasi = ParolaDogrula(yeniParola!);
            if (parolaHatasi != null) return Sonuc.Hata(parolaHatasi);
        }
        if (string.IsNullOrWhiteSpace(k.AdSoyad)) return Sonuc.Hata("Ad soyad boş olamaz.");

        using var db = new AppDbContext();
        var mevcut = await db.Kullanicilar.FirstOrDefaultAsync(x => x.Id == k.Id);
        if (mevcut == null) return Sonuc.Hata("Kullanıcı bulunamadı.");

        if (mevcut.Id == islemYapanId)
        {
            if (!k.Aktif)
                return Sonuc.Hata("Kendi hesabınızı pasif yapamazsınız.");
            if (k.Rol != KullaniciRolu.Admin)
                return Sonuc.Hata("Kendi yönetici rolünüzü kaldıramazsınız.");
        }

        bool yoneticiKaybi = mevcut.Aktif && mevcut.Rol == KullaniciRolu.Admin
                          && (!k.Aktif || k.Rol != KullaniciRolu.Admin);
        if (yoneticiKaybi)
        {
            bool baskaAktifYonetici = await db.Kullanicilar.AnyAsync(x =>
                x.Id != mevcut.Id && x.Aktif && x.Rol == KullaniciRolu.Admin);
            if (!baskaAktifYonetici)
                return Sonuc.Hata("Sistemde en az bir aktif yönetici bulunmalıdır.");
        }

        mevcut.AdSoyad = k.AdSoyad;
        mevcut.Rol = k.Rol;
        mevcut.Aktif = k.Aktif;

        if (parolaVar)
        {
            var (hash, salt) = ParolaHasher.Olustur(yeniParola!);
            mevcut.ParolaHash = hash;
            mevcut.ParolaSalt = salt;
        }

        await db.SaveChangesAsync();
        return Sonuc.Ok("Kullanıcı güncellendi.");
    }

    public async Task<Sonuc> SilAsync(int id, int islemYapanId)
    {
        using var db = new AppDbContext();
        var k = await db.Kullanicilar.FirstOrDefaultAsync(x => x.Id == id);
        if (k == null) return Sonuc.Hata("Kullanıcı bulunamadı.");
        if (k.Id == islemYapanId)
            return Sonuc.Hata("Kendi hesabınızı silemezsiniz.");

        if (k.Aktif && k.Rol == KullaniciRolu.Admin)
        {
            bool baskaAktifYonetici = await db.Kullanicilar.AnyAsync(x =>
                x.Id != k.Id && x.Aktif && x.Rol == KullaniciRolu.Admin);
            if (!baskaAktifYonetici)
                return Sonuc.Hata("Sistemde en az bir aktif yönetici bulunmalıdır.");
        }

        db.Kullanicilar.Remove(k);
        await db.SaveChangesAsync();
        return Sonuc.Ok("Kullanıcı silindi.");
    }

    public async Task<Sonuc> ParolaDegistirAsync(int kullaniciId, string mevcutParola, string yeniParola)
    {
        if (string.IsNullOrEmpty(mevcutParola))
            return Sonuc.Hata("Mevcut parolanızı girin.");
        var parolaHatasi = ParolaDogrula(yeniParola);
        if (parolaHatasi != null) return Sonuc.Hata(parolaHatasi);

        using var db = new AppDbContext();
        var kullanici = await db.Kullanicilar.FirstOrDefaultAsync(x => x.Id == kullaniciId);
        if (kullanici == null) return Sonuc.Hata("Kullanıcı bulunamadı.");
        if (!ParolaHasher.Dogrula(mevcutParola, kullanici.ParolaHash, kullanici.ParolaSalt))
            return Sonuc.Hata("Mevcut parolanız hatalı.");
        if (mevcutParola == yeniParola)
            return Sonuc.Hata("Yeni parola mevcut paroladan farklı olmalıdır.");

        var (hash, salt) = ParolaHasher.Olustur(yeniParola);
        kullanici.ParolaHash = hash;
        kullanici.ParolaSalt = salt;
        await db.SaveChangesAsync();
        return Sonuc.Ok("Parola güncellendi.");
    }

    public static string Normalize(string? kullaniciAdi) =>
        (kullaniciAdi ?? "").Trim().ToLowerInvariant();

    private static string? Dogrula(Kullanici k, string parola)
    {
        if (k.KullaniciAdi.Length == 0) return "Kullanıcı adı boş olamaz.";
        if (k.KullaniciAdi.Length < 3) return "Kullanıcı adı en az 3 karakter olmalı.";
        if (k.KullaniciAdi.Any(char.IsWhiteSpace)) return "Kullanıcı adı boşluk içeremez.";
        if (string.IsNullOrWhiteSpace(k.AdSoyad)) return "Ad soyad boş olamaz.";
        return ParolaDogrula(parola);
    }

    private static string? ParolaDogrula(string parola)
    {
        if (string.IsNullOrEmpty(parola)) return "Parola boş olamaz.";
        if (parola.Length < MinimumParolaUzunlugu)
            return $"Parola en az {MinimumParolaUzunlugu} karakter olmalıdır.";
        return null;
    }
}
