using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class OdemeService
{
    public const int MaksimumTaksit = 12;

    /// <summary>
    /// Verilen prim ve başlangıç tarihi için eşit (son taksitte yuvarlama farkı) ödeme planı üretir.
    /// İlk taksit başlangıç tarihinde, sonrakiler aylık aralıklarla vadelidir.
    /// </summary>
    public static List<Odeme> PlanOlustur(int taksitSayisi, DateTime baslangicTarihi, decimal toplamPrim)
    {
        taksitSayisi = Math.Clamp(taksitSayisi, 1, MaksimumTaksit);
        var plan = new List<Odeme>(taksitSayisi);

        if (taksitSayisi == 1)
        {
            plan.Add(new Odeme { TaksitNo = 1, VadeTarihi = baslangicTarihi.Date, Tutar = toplamPrim });
            return plan;
        }

        decimal esit = Math.Round(toplamPrim / taksitSayisi, 2, MidpointRounding.AwayFromZero);
        decimal toplam = 0m;
        for (int i = 1; i <= taksitSayisi; i++)
        {
            decimal tutar = i == taksitSayisi ? toplamPrim - toplam : esit;
            toplam += tutar;
            plan.Add(new Odeme
            {
                TaksitNo = i,
                VadeTarihi = baslangicTarihi.Date.AddMonths(i - 1),
                Tutar = tutar
            });
        }
        return plan;
    }

    /// <summary>Tahsilat yapılmamış mevcut planı yeni prim/tarihe göre yerinde günceller.</summary>
    public static void PlaniGuncelle(IList<Odeme> odemeler, DateTime baslangicTarihi, decimal toplamPrim)
    {
        if (odemeler.Count == 0) return;
        var yeni = PlanOlustur(odemeler.Count, baslangicTarihi, toplamPrim);
        for (int i = 0; i < odemeler.Count; i++)
        {
            odemeler[i].TaksitNo = yeni[i].TaksitNo;
            odemeler[i].VadeTarihi = yeni[i].VadeTarihi;
            odemeler[i].Tutar = yeni[i].Tutar;
            odemeler[i].OdendiMi = false;
            odemeler[i].OdemeTarihi = null;
        }
    }

    public async Task<List<Odeme>> ListeleAsync(int policeId)
    {
        using var db = new AppDbContext();
        return await db.Odemeler.AsNoTracking()
            .Where(o => o.PoliceId == policeId)
            .OrderBy(o => o.TaksitNo)
            .ToListAsync();
    }

    public async Task<Sonuc> TahsilEtAsync(int odemeId)
    {
        using var db = new AppDbContext();
        var o = await db.Odemeler.Include(x => x.Police).FirstOrDefaultAsync(x => x.Id == odemeId);
        if (o == null) return Sonuc.Hata("Taksit kaydı bulunamadı.");
        if (o.Police.Durum != PoliceDurumu.Bagli)
            return Sonuc.Hata("Yalnızca bağlı durumdaki poliçelerde tahsilat yapılabilir.");
        if (o.OdendiMi) return Sonuc.Hata("Bu taksit zaten tahsil edilmiş.");

        o.OdendiMi = true;
        o.OdemeTarihi = DateTime.Today;
        await db.SaveChangesAsync();
        return Sonuc.Ok($"{o.TaksitNo}. taksit tahsil edildi ({o.Tutar:N2} ₺).");
    }

    public async Task<Sonuc> TahsilatiGeriAlAsync(int odemeId)
    {
        using var db = new AppDbContext();
        var o = await db.Odemeler.FirstOrDefaultAsync(x => x.Id == odemeId);
        if (o == null) return Sonuc.Hata("Taksit kaydı bulunamadı.");
        if (!o.OdendiMi) return Sonuc.Hata("Bu taksit henüz tahsil edilmemiş.");

        o.OdendiMi = false;
        o.OdemeTarihi = null;
        await db.SaveChangesAsync();
        return Sonuc.Ok($"{o.TaksitNo}. taksitin tahsilatı geri alındı.");
    }
}
