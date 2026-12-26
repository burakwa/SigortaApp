using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class ZeyilService
{
    public async Task<Sonuc> EkleAsync(Zeyil z, int? urunTeminatiId = null, int? policeTeminatiId = null)
    {
        if (string.IsNullOrWhiteSpace(z.Aciklama))
            return Sonuc.Hata("Açıklama boş olamaz.");

        using var db = new AppDbContext();
        var p = await db.Policeler
            .Include(x => x.Teminatlar)
            .FirstOrDefaultAsync(x => x.Id == z.PoliceId);

        if (p == null) return Sonuc.Hata("Poliçe bulunamadı.");
        if (p.Durum == PoliceDurumu.Iptal) return Sonuc.Hata("İptal edilmiş poliçeye zeyil eklenemez.");
        if (p.Durum == PoliceDurumu.Teklif) return Sonuc.Hata("Teklif durumundaki kayda zeyil eklenemez.");
        if (p.Durum == PoliceDurumu.Yenilendi) return Sonuc.Hata("Yenilenmiş poliçeye zeyil eklenemez.");

        if (z.YururlukTarihi.Date < p.BaslangicTarihi.Date || z.YururlukTarihi.Date > p.BitisTarihi.Date)
            return Sonuc.Hata($"Zeyil tarihi poliçe dönemi içinde olmalı ({p.BaslangicTarihi:dd.MM.yyyy} – {p.BitisTarihi:dd.MM.yyyy}).");

        switch (z.Tur)
        {
            case ZeyilTuru.TeminatEkleme:
            {
                if (!urunTeminatiId.HasValue) return Sonuc.Hata("Eklenecek teminatı seçmelisin.");
                var ut = await db.UrunTeminatlari.AsNoTracking()
                    .Include(x => x.Teminat)
                    .FirstOrDefaultAsync(x => x.Id == urunTeminatiId.Value);
                if (ut == null) return Sonuc.Hata("Ürün teminatı bulunamadı.");
                if (p.UrunId == null || ut.UrunId != p.UrunId.Value)
                    return Sonuc.Hata("Seçilen teminat poliçenin ürününe ait değil.");
                if (p.Teminatlar.Any(t => t.Aktif && t.TeminatId == ut.TeminatId))
                    return Sonuc.Hata("Bu teminat poliçede zaten aktif.");

                db.PoliceTeminatlari.Add(new PoliceTeminati
                {
                    PoliceId = p.Id,
                    TeminatId = ut.TeminatId,
                    TeminatAdi = ut.Teminat.Ad,
                    Limit = ut.Limit,
                    KatilimPayiOrani = ut.KatilimPayiOrani,
                    BeklemeSuresiGun = ut.BeklemeSuresiGun,
                    Istisnalar = ut.Istisnalar,
                    Aktif = true,
                    EklenmeTarihi = z.YururlukTarihi.Date
                });
                break;
            }
            case ZeyilTuru.TeminatCikarma:
            {
                if (!policeTeminatiId.HasValue) return Sonuc.Hata("Çıkarılacak teminatı seçmelisin.");
                var pt = p.Teminatlar.FirstOrDefault(t => t.Id == policeTeminatiId.Value);
                if (pt == null) return Sonuc.Hata("Poliçe teminatı bulunamadı.");
                if (!pt.Aktif) return Sonuc.Hata("Bu teminat zaten pasif durumda.");
                pt.Aktif = false;
                pt.CikarilmaTarihi = z.YururlukTarihi.Date;
                break;
            }
            default:
                break;
        }

        if (z.PrimFarki != 0)
        {
            if (p.Prim + z.PrimFarki < 0)
                return Sonuc.Hata("Prim farkı poliçe primini negatife düşüremez.");
            p.Prim += z.PrimFarki;
        }

        int maxNo = await db.Zeyiller.IgnoreQueryFilters()
            .Where(x => x.PoliceId == p.Id)
            .Select(x => (int?)x.ZeyilNo)
            .MaxAsync() ?? 0;

        z.ZeyilNo = maxNo + 1;
        z.OlusturmaTarihi = DateTime.Now;
        z.PoliceId = p.Id;
        db.Zeyiller.Add(z);
        await db.SaveChangesAsync();
        return Sonuc.Ok("Zeyilname eklendi.");
    }

    public async Task<List<Secenek>> TeminatSecenekleriAsync(int policeId, bool ekleme)
    {
        using var db = new AppDbContext();
        var p = await db.Policeler.AsNoTracking()
            .Include(x => x.Teminatlar)
            .FirstOrDefaultAsync(x => x.Id == policeId);
        if (p == null) return new List<Secenek>();

        if (ekleme)
        {
            if (!p.UrunId.HasValue) return new List<Secenek>();
            var aktifTeminatIdleri = p.Teminatlar.Where(t => t.Aktif).Select(t => t.TeminatId).ToList();

            var liste = await db.UrunTeminatlari.AsNoTracking()
                .Include(x => x.Teminat)
                .Where(x => x.UrunId == p.UrunId.Value && !aktifTeminatIdleri.Contains(x.TeminatId))
                .OrderBy(x => x.Teminat.Ad)
                .ToListAsync();

            return liste.Select(x => new Secenek
            {
                Id = x.Id,
                Gorunum = $"{x.Teminat.Ad}  ·  {(x.Limit == null ? "Limitsiz" : $"{x.Limit:N0} ₺")}"
            }).ToList();
        }
        else
        {
            return p.Teminatlar
                .Where(t => t.Aktif)
                .OrderBy(t => t.TeminatAdi)
                .Select(t => new Secenek { Id = t.Id, Gorunum = t.TeminatAdi })
                .ToList();
        }
    }
}
