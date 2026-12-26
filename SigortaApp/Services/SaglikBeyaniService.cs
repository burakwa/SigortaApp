using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class SaglikBeyaniService
{
    public async Task<SaglikBeyani?> GetirAsync(int musteriId)
    {
        using var db = new AppDbContext();
        return await db.SaglikBeyanlari.AsNoTracking().FirstOrDefaultAsync(b => b.MusteriId == musteriId);
    }

    public async Task<Sonuc> KaydetAsync(SaglikBeyani b)
    {
        b.Aciklama = string.IsNullOrWhiteSpace(b.Aciklama) ? null : b.Aciklama.Trim();
        if (b.BoyCm < 100 || b.BoyCm > 250) return Sonuc.Hata("Boy 100 ile 250 cm arasında olmalı.");
        if (b.KiloKg < 30m || b.KiloKg > 300m) return Sonuc.Hata("Kilo 30 ile 300 kg arasında olmalı.");

        using var db = new AppDbContext();
        if (!await db.Musteriler.AnyAsync(m => m.Id == b.MusteriId))
            return Sonuc.Hata("Müşteri bulunamadı.");

        var mevcut = await db.SaglikBeyanlari.FirstOrDefaultAsync(x => x.MusteriId == b.MusteriId);
        if (mevcut == null)
        {
            b.GuncellemeTarihi = DateTime.Now;
            db.SaglikBeyanlari.Add(b);
        }
        else
        {
            mevcut.BoyCm = b.BoyCm;
            mevcut.KiloKg = b.KiloKg;
            mevcut.SigaraKullaniyor = b.SigaraKullaniyor;
            mevcut.KronikHastalikVar = b.KronikHastalikVar;
            mevcut.DuzenliIlacKullaniyor = b.DuzenliIlacKullaniyor;
            mevcut.GecirilmisAmeliyatVar = b.GecirilmisAmeliyatVar;
            mevcut.AlerjiVar = b.AlerjiVar;
            mevcut.AileGecmisiVar = b.AileGecmisiVar;
            mevcut.Aciklama = b.Aciklama;
            mevcut.GuncellemeTarihi = DateTime.Now;
        }

        await db.SaveChangesAsync();
        return Sonuc.Ok("Sağlık beyanı kaydedildi.");
    }
}
