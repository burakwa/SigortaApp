using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Helpers;
using SigortaApp.Models;

namespace SigortaApp.Services;

public class PoliceService
{
    public async Task<List<PoliceSatiri>> AraAsync(string? metin, string? durumFiltresi = null)
    {
        using var db = new AppDbContext();
        var liste = await db.Policeler.AsNoTracking()
            .Include(p => p.Musteri)
            .Include(p => p.Urun)
            .OrderByDescending(p => p.BaslangicTarihi)
            .ToListAsync();

        var kelimeler = AramaYardimcisi.KelimelereBol(metin);
        if (kelimeler.Length > 0)
        {
            liste = liste.Where(p => AramaYardimcisi.TumKelimelerEslesiyor(
                kelimeler, p.PoliceNo, p.Musteri.Ad, p.Musteri.Soyad, p.Musteri.AdSoyad,
                p.Musteri.TcKimlikNo, p.Urun?.Ad)).ToList();
        }

        var satirlar = liste.Select(p => new PoliceSatiri
        {
            Id = p.Id,
            PoliceNo = p.PoliceNo,
            MusteriAdSoyad = p.Musteri.AdSoyad,
            UrunAdi = p.Urun?.Ad ?? "—",
            BaslangicTarihi = p.BaslangicTarihi,
            BitisTarihi = p.BitisTarihi,
            Prim = p.Prim,
            Durum = DurumMetni(p),
            HamDurum = p.Durum
        }).ToList();

        if (!string.IsNullOrWhiteSpace(durumFiltresi) && durumFiltresi != "Tümü")
            satirlar = satirlar.Where(s => s.Durum == durumFiltresi).ToList();

        return satirlar;
    }

    public async Task<decimal> ZeyilPrimFarkiGetirAsync(int policeId)
    {
        using var db = new AppDbContext();
        var farklar = await db.Zeyiller.AsNoTracking()
            .Where(z => z.PoliceId == policeId)
            .Select(z => z.PrimFarki)
            .ToListAsync();
        return farklar.Sum();
    }

    public async Task<Police?> GetirAsync(int id)
    {
        using var db = new AppDbContext();
        return await db.Policeler.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<PoliceDetay?> DetayGetirAsync(int id)
    {
        using var db = new AppDbContext();
        var p = await db.Policeler.AsNoTracking()
            .Include(x => x.Musteri)
            .Include(x => x.Urun)
            .Include(x => x.Teminatlar).ThenInclude(t => t.Teminat)
            .Include(x => x.AileBireyleri)
            .Include(x => x.Zeyiller)
            .Include(x => x.Hasarlar).ThenInclude(h => h.PoliceTeminati)
            .Include(x => x.Odemeler)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p == null) return null;

        var teminatlar = p.Teminatlar
            .OrderByDescending(t => t.Aktif)
            .ThenBy(t => t.TeminatAdi)
            .Select(t =>
            {
                decimal kullanilan = p.Hasarlar
                    .Where(h => h.PoliceTeminatiId == t.Id && h.Durum != HasarDurumu.Reddedildi)
                    .Sum(h => h.Tutar);
                return new PoliceTeminatiSatiri
                {
                    Id = t.Id,
                    TeminatAdi = string.IsNullOrWhiteSpace(t.TeminatAdi) ? (t.Teminat?.Ad ?? "Teminat") : t.TeminatAdi,
                    Limit = t.Limit == null ? "Limitsiz" : $"{t.Limit:N2} ₺",
                    Kullanilan = $"{kullanilan:N2} ₺",
                    Kalan = t.Limit == null ? "Limitsiz" : $"{Math.Max(0m, t.Limit.Value - kullanilan):N2} ₺",
                    KatilimPayi = $"%{t.KatilimPayiOrani:0.##}",
                    BeklemeSuresi = t.BeklemeSuresiGun == 0 ? "Yok" : $"{t.BeklemeSuresiGun} gün",
                    Istisnalar = t.Istisnalar ?? "",
                    EklenmeTarihi = t.EklenmeTarihi,
                    Aktif = t.Aktif,
                    Durum = t.Aktif ? "Aktif" : $"Çıkarıldı ({t.CikarilmaTarihi:dd.MM.yyyy})"
                };
            }).ToList();

        var aile = p.AileBireyleri
            .OrderBy(a => a.Yakinlik)
            .ThenBy(a => a.Ad)
            .ToList();

        var zeyiller = p.Zeyiller
            .OrderByDescending(z => z.ZeyilNo)
            .Select(z => new ZeyilSatiri
            {
                Id = z.Id,
                PoliceId = z.PoliceId,
                PoliceNo = p.PoliceNo,
                MusteriAdSoyad = p.Musteri.AdSoyad,
                ZeyilNo = z.ZeyilNo,
                Tur = z.Tur,
                TurMetni = ZeyilTurMetni(z.Tur),
                YururlukTarihi = z.YururlukTarihi,
                Aciklama = z.Aciklama,
                PrimFarki = z.PrimFarki
            }).ToList();

        var hasarlar = p.Hasarlar
            .OrderByDescending(h => h.HasarTarihi)
            .Select(h => new HasarSatiri
            {
                Id = h.Id,
                PoliceNo = p.PoliceNo,
                MusteriAdSoyad = p.Musteri.AdSoyad,
                TeminatAdi = h.PoliceTeminati?.TeminatAdi ?? "—",
                HasarTarihi = h.HasarTarihi,
                Aciklama = h.Aciklama,
                Tutar = h.Tutar,
                Durum = HasarService.DurumMetni(h.Durum),
                DurumKodu = h.Durum
            }).ToList();

        var odemeler = p.Odemeler
            .OrderBy(o => o.TaksitNo)
            .Select(o => new OdemeSatiri
            {
                Id = o.Id,
                TaksitNo = o.TaksitNo,
                VadeTarihi = o.VadeTarihi,
                Tutar = o.Tutar,
                OdendiMi = o.OdendiMi,
                OdemeTarihi = o.OdemeTarihi,
                Durum = o.OdendiMi ? "Ödendi" : (o.VadeTarihi.Date < DateTime.Today ? "Gecikti" : "Bekliyor"),
                OdemeTarihiMetni = o.OdemeTarihi.HasValue ? o.OdemeTarihi.Value.ToString("dd.MM.yyyy") : "—"
            }).ToList();

        return new PoliceDetay
        {
            Police = p,
            Musteri = p.Musteri,
            UrunAdi = p.Urun?.Ad ?? "Ürün tanımlı değil",
            DurumMetni = DurumMetni(p),
            Teminatlar = teminatlar,
            AileBireyleri = aile,
            Zeyiller = zeyiller,
            Hasarlar = hasarlar,
            Odemeler = odemeler
        };
    }

    public async Task<string> YeniPoliceNoAsync(PoliceDurumu durum = PoliceDurumu.Bagli)
    {
        using var db = new AppDbContext();
        return await YeniPoliceNoAsync(db, durum);
    }

    private static async Task<string> YeniPoliceNoAsync(AppDbContext db, PoliceDurumu durum)
    {
        string onek = (durum == PoliceDurumu.Teklif ? "TK" : "PL") + $"-{DateTime.Today.Year}-";

        var mevcutlar = await db.Policeler.IgnoreQueryFilters()
            .Where(p => p.PoliceNo.StartsWith(onek))
            .Select(p => p.PoliceNo)
            .ToListAsync();

        int enBuyuk = 0;
        foreach (var no in mevcutlar)
            if (int.TryParse(no[onek.Length..], out int n) && n > enBuyuk) enBuyuk = n;

        return $"{onek}{enBuyuk + 1:D5}";
    }

    public async Task<Sonuc> EkleAsync(Police p, int taksitSayisi = 1)
    {
        if (taksitSayisi < 1 || taksitSayisi > OdemeService.MaksimumTaksit)
            return Sonuc.Hata($"Taksit sayısı 1 ile {OdemeService.MaksimumTaksit} arasında olmalı.");

        var hata = Dogrula(p);
        if (hata != null) return Sonuc.Hata(hata);

        p.PoliceNo = p.PoliceNo.Trim().ToUpperInvariant();

        using var db = new AppDbContext();

        if (!await db.Musteriler.AnyAsync(m => m.Id == p.MusteriId))
            return Sonuc.Hata("Müşteri bulunamadı.");

        if (await db.Policeler.IgnoreQueryFilters().AnyAsync(x => x.PoliceNo == p.PoliceNo))
            return Sonuc.Hata("Bu poliçe no zaten kullanılıyor.");

        p.Durum = p.Durum == PoliceDurumu.Teklif ? PoliceDurumu.Teklif : PoliceDurumu.Bagli;
        p.TanzimTarihi = DateTime.Now;

        if (p.NetPrim <= 0) p.NetPrim = p.Prim;
        if (p.VergiTutari < 0) p.VergiTutari = 0;

        p.Odemeler.Clear();
        p.Odemeler.AddRange(OdemeService.PlanOlustur(taksitSayisi, p.BaslangicTarihi, p.Prim));

        // Ürünün güncel teminatlarını poliçeye kopyala
        if (p.UrunId.HasValue)
        {
            var urun = await db.Urunler.AsNoTracking().FirstOrDefaultAsync(u => u.Id == p.UrunId.Value);
            if (urun == null) return Sonuc.Hata("Ürün bulunamadı.");

            var urunTeminatlari = await db.UrunTeminatlari.AsNoTracking()
                .Include(x => x.Teminat)
                .Where(x => x.UrunId == p.UrunId.Value)
                .ToListAsync();

            foreach (var ut in urunTeminatlari)
            {
                p.Teminatlar.Add(new PoliceTeminati
                {
                    TeminatId = ut.TeminatId,
                    TeminatAdi = ut.Teminat.Ad,
                    Limit = ut.Limit,
                    KatilimPayiOrani = ut.KatilimPayiOrani,
                    BeklemeSuresiGun = ut.BeklemeSuresiGun,
                    Istisnalar = ut.Istisnalar,
                    Aktif = true,
                    EklenmeTarihi = p.BaslangicTarihi.Date
                });
            }
        }

        db.Policeler.Add(p);
        await db.SaveChangesAsync();
        return Sonuc.Ok(p.Durum == PoliceDurumu.Teklif ? "Teklif kaydedildi." : "Poliçe eklendi.");
    }

    public async Task<Sonuc> GuncelleAsync(Police p)
    {
        var hata = Dogrula(p);
        if (hata != null) return Sonuc.Hata(hata);

        p.PoliceNo = p.PoliceNo.Trim().ToUpperInvariant();

        using var db = new AppDbContext();
        var mevcut = await db.Policeler
            .Include(x => x.Teminatlar)
            .Include(x => x.Odemeler)
            .FirstOrDefaultAsync(x => x.Id == p.Id);
        if (mevcut == null) return Sonuc.Hata("Poliçe bulunamadı.");
        if (mevcut.Durum == PoliceDurumu.Iptal)
            return Sonuc.Hata("İptal edilmiş poliçe düzenlenemez.");
        if (mevcut.Durum == PoliceDurumu.Yenilendi)
            return Sonuc.Hata("Yenilenmiş poliçe düzenlenemez.");

        if (await db.Policeler.IgnoreQueryFilters().AnyAsync(x => x.PoliceNo == p.PoliceNo && x.Id != p.Id))
            return Sonuc.Hata("Bu poliçe no başka bir poliçede kullanılıyor.");

        bool primVeyaBaslangicDegisti = mevcut.Prim != p.Prim || mevcut.BaslangicTarihi.Date != p.BaslangicTarihi.Date;
        if (primVeyaBaslangicDegisti && mevcut.Odemeler.Any(o => o.OdendiMi))
            return Sonuc.Hata("Tahsil edilmiş taksit bulunduğu için prim veya başlangıç tarihi değiştirilemez.");

        bool urunIlkKezAtaniyor = mevcut.UrunId == null && p.UrunId.HasValue;
        if (urunIlkKezAtaniyor)
        {
            var urun = await db.Urunler.AsNoTracking().FirstOrDefaultAsync(u => u.Id == p.UrunId!.Value);
            if (urun == null) return Sonuc.Hata("Ürün bulunamadı.");

            var urunTeminatlari = await db.UrunTeminatlari.AsNoTracking()
                .Include(x => x.Teminat)
                .Where(x => x.UrunId == p.UrunId!.Value)
                .ToListAsync();

            foreach (var ut in urunTeminatlari)
            {
                if (mevcut.Teminatlar.Any(t => t.Aktif && t.TeminatId == ut.TeminatId)) continue;
                mevcut.Teminatlar.Add(new PoliceTeminati
                {
                    TeminatId = ut.TeminatId,
                    TeminatAdi = ut.Teminat.Ad,
                    Limit = ut.Limit,
                    KatilimPayiOrani = ut.KatilimPayiOrani,
                    BeklemeSuresiGun = ut.BeklemeSuresiGun,
                    Istisnalar = ut.Istisnalar,
                    Aktif = true,
                    EklenmeTarihi = p.BaslangicTarihi.Date
                });
            }

            mevcut.UrunId = p.UrunId;
        }

        mevcut.PoliceNo = p.PoliceNo;
        mevcut.BaslangicTarihi = p.BaslangicTarihi;
        mevcut.BitisTarihi = p.BitisTarihi;
        mevcut.NetPrim = p.NetPrim;
        mevcut.VergiTutari = p.VergiTutari;
        mevcut.Prim = p.Prim;

        if (primVeyaBaslangicDegisti && mevcut.Odemeler.Count > 0)
            OdemeService.PlaniGuncelle(mevcut.Odemeler, p.BaslangicTarihi, p.Prim);

        await db.SaveChangesAsync();
        return Sonuc.Ok("Poliçe güncellendi.");
    }

    public async Task<Sonuc> TeklifeCevirAsync(int id)
    {
        using var db = new AppDbContext();
        var p = await db.Policeler
            .Include(x => x.Teminatlar)
            .Include(x => x.Odemeler)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return Sonuc.Hata("Kayıt bulunamadı.");
        if (p.Durum != PoliceDurumu.Teklif)
            return Sonuc.Hata("Yalnızca teklif durumundaki kayıtlar poliçeleştirilebilir.");
        if (p.Prim <= 0)
            return Sonuc.Hata("Prim 0'dan büyük olmalı.");

        if (p.BaslangicTarihi.Date < DateTime.Today)
        {
            p.BaslangicTarihi = DateTime.Today;
            if (p.BitisTarihi.Date <= p.BaslangicTarihi.Date)
                p.BitisTarihi = p.BaslangicTarihi.AddYears(1);
        }
        if (p.BitisTarihi.Date <= p.BaslangicTarihi.Date)
            return Sonuc.Hata("Bitiş tarihi başlangıç tarihinden sonra olmalı.");

        p.PoliceNo = await YeniPoliceNoAsync(db, PoliceDurumu.Bagli);
        p.Durum = PoliceDurumu.Bagli;
        p.TanzimTarihi = DateTime.Now;

        if (p.Odemeler.Count > 0)
            OdemeService.PlaniGuncelle(p.Odemeler, p.BaslangicTarihi, p.Prim);

        if (p.Teminatlar.Count == 0 && p.UrunId.HasValue)
        {
            var urunTeminatlari = await db.UrunTeminatlari.AsNoTracking()
                .Include(x => x.Teminat)
                .Where(x => x.UrunId == p.UrunId.Value)
                .ToListAsync();
            foreach (var ut in urunTeminatlari)
            {
                p.Teminatlar.Add(new PoliceTeminati
                {
                    TeminatId = ut.TeminatId,
                    TeminatAdi = ut.Teminat.Ad,
                    Limit = ut.Limit,
                    KatilimPayiOrani = ut.KatilimPayiOrani,
                    BeklemeSuresiGun = ut.BeklemeSuresiGun,
                    Istisnalar = ut.Istisnalar,
                    Aktif = true,
                    EklenmeTarihi = p.BaslangicTarihi.Date
                });
            }
        }

        await db.SaveChangesAsync();
        return Sonuc.Ok($"Poliçeleştirildi: {p.PoliceNo}");
    }

    public async Task<Sonuc> YenileAsync(int id)
    {
        using var db = new AppDbContext();
        var eski = await db.Policeler
            .Include(p => p.Teminatlar)
            .Include(p => p.AileBireyleri)
            .Include(p => p.Odemeler)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (eski == null) return Sonuc.Hata("Poliçe bulunamadı.");
        if (eski.Durum == PoliceDurumu.Teklif)
            return Sonuc.Hata("Teklif önce poliçeleştirilmeli.");
        if (eski.Durum == PoliceDurumu.Iptal)
            return Sonuc.Hata("İptal edilmiş poliçe yenilenemez.");
        if (eski.Durum == PoliceDurumu.Yenilendi)
            return Sonuc.Hata("Bu poliçe zaten yenilenmiş.");
        if (await db.Policeler.IgnoreQueryFilters().AnyAsync(p => p.OncekiPoliceId == eski.Id))
            return Sonuc.Hata("Bu poliçe için zaten bir yenileme kaydı bulunuyor.");

        string yeniNo = await YeniPoliceNoAsync(db, PoliceDurumu.Bagli);
        var yeniBaslangic = eski.BitisTarihi.Date;
        var yeniBitis = yeniBaslangic.AddYears(1);

        var yeni = new Police
        {
            PoliceNo = yeniNo,
            MusteriId = eski.MusteriId,
            UrunId = eski.UrunId,
            TanzimTarihi = DateTime.Now,
            BaslangicTarihi = yeniBaslangic,
            BitisTarihi = yeniBitis,
            NetPrim = eski.NetPrim,
            VergiTutari = eski.VergiTutari,
            Prim = eski.Prim,
            Durum = PoliceDurumu.Bagli,
            OncekiPoliceId = eski.Id
        };

        foreach (var t in eski.Teminatlar.Where(t => t.Aktif))
        {
            yeni.Teminatlar.Add(new PoliceTeminati
            {
                TeminatId = t.TeminatId,
                TeminatAdi = t.TeminatAdi,
                Limit = t.Limit,
                KatilimPayiOrani = t.KatilimPayiOrani,
                BeklemeSuresiGun = t.BeklemeSuresiGun,
                Istisnalar = t.Istisnalar,
                Aktif = true,
                EklenmeTarihi = yeniBaslangic
            });
        }

        foreach (var a in eski.AileBireyleri)
        {
            yeni.AileBireyleri.Add(new AileBireyi
            {
                TcKimlikNo = a.TcKimlikNo,
                Ad = a.Ad,
                Soyad = a.Soyad,
                DogumTarihi = a.DogumTarihi,
                Yakinlik = a.Yakinlik
            });
        }

        int taksitSayisi = eski.Odemeler.Count > 0 ? eski.Odemeler.Count : 1;
        yeni.Odemeler.AddRange(OdemeService.PlanOlustur(taksitSayisi, yeniBaslangic, yeni.Prim));

        eski.Durum = PoliceDurumu.Yenilendi;
        db.Policeler.Add(yeni);
        await db.SaveChangesAsync();
        return Sonuc.Ok($"Poliçe yenilendi: {yeniNo}");
    }

    public async Task<Sonuc<IptalHesabi>> IptalHesaplaAsync(int policeId, DateTime iptalTarihi, IptalYontemi yontem)
    {
        using var db = new AppDbContext();
        var p = await db.Policeler.AsNoTracking().FirstOrDefaultAsync(x => x.Id == policeId);
        if (p == null) return Sonuc<IptalHesabi>.Hata("Poliçe bulunamadı.");
        if (p.Durum == PoliceDurumu.Iptal) return Sonuc<IptalHesabi>.Hata("Poliçe zaten iptal edilmiş.");
        if (p.Durum != PoliceDurumu.Bagli)
            return Sonuc<IptalHesabi>.Hata("Yalnızca aktif (bağlı) poliçeler iptal edilebilir.");
        if (p.BitisTarihi.Date < DateTime.Today)
            return Sonuc<IptalHesabi>.Hata("Süresi dolmuş poliçe iptal edilemez; yenileme yapabilirsiniz.");
        if (iptalTarihi.Date < p.BaslangicTarihi.Date)
            return Sonuc<IptalHesabi>.Hata($"İptal tarihi poliçe başlangıcından ({p.BaslangicTarihi:dd.MM.yyyy}) önce olamaz.");
        if (iptalTarihi.Date > p.BitisTarihi.Date)
            return Sonuc<IptalHesabi>.Hata("İptal tarihi poliçe bitiş tarihinden sonra olamaz.");

        int toplamGun = Math.Max(1, (p.BitisTarihi.Date - p.BaslangicTarihi.Date).Days);
        int gecenGun = Math.Max(1, (iptalTarihi.Date - p.BaslangicTarihi.Date).Days);

        decimal kazanilan;
        string aciklama;

        if (yontem == IptalYontemi.GunEsasli)
        {
            kazanilan = Math.Round(p.Prim * gecenGun / toplamGun, 2, MidpointRounding.AwayFromZero);
            aciklama = $"Gün esaslı hesap: {gecenGun}/{toplamGun} gün";
        }
        else
        {
            var oranlar = await db.KisaDonemOranlari.AsNoTracking().OrderBy(k => k.MaxGun).ToListAsync();
            var oran = oranlar.FirstOrDefault(k => gecenGun <= k.MaxGun)?.PrimOrani ?? 100m;
            kazanilan = Math.Round(p.Prim * oran / 100m, 2, MidpointRounding.AwayFromZero);
            aciklama = $"Kısa dönem tarifesi: {gecenGun} gün için %{oran:0.##}";
        }

        decimal iade = Math.Round(p.Prim - kazanilan, 2, MidpointRounding.AwayFromZero);
        if (iade < 0) iade = 0;

        return Sonuc<IptalHesabi>.Ok(new IptalHesabi
        {
            IptalTarihi = iptalTarihi.Date,
            Yontem = yontem,
            GecenGun = gecenGun,
            ToplamGun = toplamGun,
            BrutPrim = p.Prim,
            KazanilanPrim = kazanilan,
            IadeTutari = iade,
            Aciklama = aciklama
        });
    }

    public async Task<Sonuc> IptalEtAsync(int id, DateTime iptalTarihi, IptalYontemi yontem, string? neden)
    {
        var hesapSonuc = await IptalHesaplaAsync(id, iptalTarihi, yontem);
        if (!hesapSonuc.Basarili || hesapSonuc.Veri == null)
            return Sonuc.Hata(hesapSonuc.Mesaj);

        var h = hesapSonuc.Veri;
        using var db = new AppDbContext();
        var p = await db.Policeler.FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return Sonuc.Hata("Poliçe bulunamadı.");

        p.Durum = PoliceDurumu.Iptal;
        p.IptalTarihi = h.IptalTarihi;
        p.IptalNedeni = string.IsNullOrWhiteSpace(neden) ? null : neden.Trim();
        p.IptalHesapYontemi = yontem;
        p.KazanilanPrim = h.KazanilanPrim;
        p.IadeTutari = h.IadeTutari;

        await db.SaveChangesAsync();
        return Sonuc.Ok($"Poliçe iptal edildi. İade tutarı: {h.IadeTutari:N2} ₺");
    }

    public static string DurumMetni(Police p)
    {
        switch (p.Durum)
        {
            case PoliceDurumu.Teklif: return "Teklif";
            case PoliceDurumu.Iptal: return "İptal";
            case PoliceDurumu.Yenilendi: return "Yenilendi";
        }
        return p.BitisTarihi.Date < DateTime.Today ? "Süresi Dolmuş" : "Aktif";
    }

    public static string ZeyilTurMetni(ZeyilTuru tur) => tur switch
    {
        ZeyilTuru.TeminatEkleme => "Teminat Ekleme",
        ZeyilTuru.TeminatCikarma => "Teminat Çıkarma",
        ZeyilTuru.SigortaliEkleme => "Sigortalı Ekleme",
        _ => "Sigortalı Çıkarma"
    };

    private static string? Dogrula(Police p)
    {
        if (string.IsNullOrWhiteSpace(p.PoliceNo)) return "Poliçe no boş olamaz.";
        if (p.MusteriId <= 0) return "Müşteri seçmelisin.";
        if (p.BitisTarihi.Date <= p.BaslangicTarihi.Date)
            return "Bitiş tarihi başlangıç tarihinden sonra olmalı.";
        if (p.Prim <= 0) return "Prim 0'dan büyük olmalı.";
        return null;
    }

    public async Task<List<PoliceSecenegi>> HasarIcinSecenekleriGetirAsync()
    {
        using var db = new AppDbContext();
        var liste = await db.Policeler.AsNoTracking()
            .Include(p => p.Musteri)
            .Where(p => p.Durum != PoliceDurumu.Iptal && p.Durum != PoliceDurumu.Teklif)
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

    public async Task<PoliceSecenegi?> PoliceSecenegiGetirAsync(int id)
    {
        using var db = new AppDbContext();
        var p = await db.Policeler.AsNoTracking()
            .Include(x => x.Musteri)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return null;

        return new PoliceSecenegi
        {
            Id = p.Id,
            Gorunum = $"{p.PoliceNo}  ·  {p.Musteri.AdSoyad}",
            Baslangic = p.BaslangicTarihi,
            Bitis = p.BitisTarihi
        };
    }
}
