using Microsoft.EntityFrameworkCore;
using SigortaApp.Helpers;
using SigortaApp.Models;
using SigortaApp.Services;

namespace SigortaApp.Data;

/// <summary>
/// Uygulama ilk açıldığında veya "Demo verisini sıfırla" denildiğinde
/// veritabanını temizler ve düzenli, gerçekçi örnek verilerle doldurur.
/// </summary>
public static class DemoVeri
{
    public const string Surum = "2026.3";
    private const string SurumAnahtari = "DemoVeriSurumu";

    private sealed record Kapsam(string Kod, decimal? Limit, decimal Katilim, int Bekleme, string? Istisna);
    private sealed record UrunTanimi(string Kod, string Ad, UrunTuru Tur, string Aciklama, decimal TabanPrim, Kapsam[] Kapsamlar);
    private sealed record MusteriTanimi(string Ad, string Soyad, DateTime Dogum, string Telefon, string Email, string Adres);

    private static Kapsam K(string kod, decimal? limit, decimal katilim, int bekleme, string? istisna = null)
        => new(kod, limit, katilim, bekleme, istisna);

    public static async Task GerekirseYukleAsync()
    {
        using var db = new AppDbContext();
        var mevcut = await db.Ayarlar.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Anahtar == SurumAnahtari);
        if (mevcut?.Deger == Surum) return;

        await SifirlaVeYukleAsync(db);
    }

    public static async Task<(int MusteriSayisi, int PoliceSayisi)> SifirlaVeYukleAsync()
    {
        using var db = new AppDbContext();
        return await SifirlaVeYukleAsync(db);
    }

    private static async Task<(int MusteriSayisi, int PoliceSayisi)> SifirlaVeYukleAsync(AppDbContext db)
    {
        var today = DateTime.Today;

        // --- 1) Temizlik (bağımlı tablolardan ana tablolara doğru) ---
        await db.Provizyonlar.IgnoreQueryFilters().ExecuteDeleteAsync();
        await db.SaglikBeyanlari.IgnoreQueryFilters().ExecuteDeleteAsync();
        await db.Odemeler.IgnoreQueryFilters().ExecuteDeleteAsync();
        await db.Hasarlar.IgnoreQueryFilters().ExecuteDeleteAsync();
        await db.Zeyiller.IgnoreQueryFilters().ExecuteDeleteAsync();
        await db.PoliceTeminatlari.IgnoreQueryFilters().ExecuteDeleteAsync();
        await db.AileBireyleri.IgnoreQueryFilters().ExecuteDeleteAsync();
        await db.Policeler.IgnoreQueryFilters().ExecuteDeleteAsync();
        await db.UrunTeminatlari.ExecuteDeleteAsync();
        await db.Tarifeler.ExecuteDeleteAsync();
        await db.Vergiler.ExecuteDeleteAsync();
        await db.KisaDonemOranlari.ExecuteDeleteAsync();
        await db.Urunler.ExecuteDeleteAsync();
        await db.Teminatlar.ExecuteDeleteAsync();
        await db.Kurumlar.ExecuteDeleteAsync();
        await db.Musteriler.IgnoreQueryFilters().ExecuteDeleteAsync();
        await db.Ayarlar.ExecuteDeleteAsync();

        // --- 2) Ayarlar, kısa dönem oranları, teminat kataloğu ---
        db.Ayarlar.AddRange(
            new Ayar { Anahtar = "HatirlatmaGunu", Deger = "30" },
            new Ayar { Anahtar = "SirketAdi", Deger = "SigortaApp" },
            new Ayar { Anahtar = SurumAnahtari, Deger = Surum });

        var kisaDonemler = new (int Gun, decimal Oran)[]
        {
            (15, 20m), (30, 35m), (45, 50m), (60, 65m), (90, 80m), (365, 100m)
        };
        foreach (var (gun, oran) in kisaDonemler)
            db.KisaDonemOranlari.Add(new KisaDonemOrani { MaxGun = gun, PrimOrani = oran });

        var teminatTanimlari = new (string Kod, string Ad, string Aciklama)[]
        {
            ("YATARAK", "Yatarak Tedavi", "Hastane yatışı, ameliyat ve refakat masrafları"),
            ("AYAKTA", "Ayakta Tedavi", "Poliklinik muayene, tetkik ve ilaç giderleri"),
            ("DIS", "Diş Tedavisi", "Diş muayenesi, dolgu, kanal ve protez işlemleri"),
            ("DOGUM", "Doğum ve Gebelik", "Gebelik takibi ve doğum giderleri"),
            ("CHECKUP", "Check-up", "Yıllık kapsamlı sağlık taraması"),
            ("GOZLUK", "Gözlük ve Kontakt Lens", "Optik cam, çerçeve ve kontakt lens giderleri"),
            ("FIZIK", "Fizik Tedavi", "Fizik tedavi ve rehabilitasyon seansları"),
            ("AMBULANS", "Ambulans ve Acil Nakil", "Acil durum ambulans ve nakil giderleri"),
            ("ONKOLOJI", "Onkoloji Tedavisi", "Kanser tanı, tedavi ve takip giderleri"),
            ("PSIKIYATRI", "Psikiyatri", "Ayaktan psikiyatri ve psikoterapi giderleri"),
            ("YURTDISI", "Yurt Dışı Tedavi", "Yurt dışında görülen zorunlu tedavi giderleri"),
            ("YOGUNBAKIM", "Yoğun Bakım", "Yoğun bakım yatış ve tedavi giderleri")
        };

        var teminatlar = new Dictionary<string, Teminat>();
        foreach (var t in teminatTanimlari)
        {
            var teminat = new Teminat { Kod = t.Kod, Ad = t.Ad, Aciklama = t.Aciklama };
            teminatlar[t.Kod] = teminat;
            db.Teminatlar.Add(teminat);
        }

        // --- 2b) Anlaşmalı kurumlar ---
        var kurumTanimlari = new (string Anahtar, string Ad, KurumTuru Tur, string Sehir, string Telefon, decimal Indirim, int BasGun, int? BitisGun, bool Aktif)[]
        {
            ("acibadem", "Acıbadem Hastanesi", KurumTuru.Hastane, "İstanbul", "0216 500 44 00", 15m, -500, 300, true),
            ("memorial", "Memorial Şişli Hastanesi", KurumTuru.Hastane, "İstanbul", "0212 314 66 66", 12m, -450, 200, true),
            ("hacettepe", "Hacettepe Üniversitesi Hastanesi", KurumTuru.Hastane, "Ankara", "0312 305 50 00", 10m, -600, null, true),
            ("baskent", "Başkent Üniversitesi Ankara Hastanesi", KurumTuru.Hastane, "Ankara", "0312 203 68 68", 12m, -600, 240, true),
            ("ege", "Ege Üniversitesi Tıp Fakültesi", KurumTuru.Hastane, "İzmir", "0232 390 11 11", 8m, -700, 120, true),
            ("medicalpark", "Medical Park Tıp Merkezi", KurumTuru.TipMerkezi, "Bursa", "0224 444 44 44", 10m, -300, 250, true),
            ("kayseri-sehir", "Kayseri Şehir Hastanesi", KurumTuru.Hastane, "Kayseri", "0352 336 88 88", 7m, -450, 310, true),
            ("antalya-yasam", "Antalya Yaşam Hastanesi", KurumTuru.Hastane, "Antalya", "0242 320 40 40", 10m, -350, 220, true),
            ("duzen-lab", "Düzen Laboratuvarları", KurumTuru.Laboratuvar, "Ankara", "0312 295 71 00", 20m, -500, 180, true),
            ("izmir-lab", "İzmir Sağlık Laboratuvarı", KurumTuru.Laboratuvar, "İzmir", "0232 489 20 20", 15m, -180, 150, true),
            ("antalya-goruntuleme", "Antalya Görüntüleme Merkezi", KurumTuru.GoruntulemeMerkezi, "Antalya", "0242 606 16 16", 12m, -200, 60, true),
            ("kadikoy-poliklinik", "Kadıköy Poliklinik", KurumTuru.Poliklinik, "İstanbul", "0216 555 12 34", 5m, -100, 95, true),
            ("eskisehir-tip", "Eskişehir Sağlık Tıp Merkezi", KurumTuru.TipMerkezi, "Eskişehir", "0222 322 45 45", 8m, -250, 200, true),
            ("trabzon-tip", "Trabzon Karadeniz Tıp Merkezi", KurumTuru.TipMerkezi, "Trabzon", "0462 321 40 40", 6m, -200, 90, true),
            ("eskisehir-poliklinik", "Eskişehir Özel Polikliniği", KurumTuru.Poliklinik, "Eskişehir", "0222 230 00 00", 5m, -400, -25, true),
            ("yildiz-eczane", "Yıldız Eczanesi", KurumTuru.Eczane, "İstanbul", "0216 355 00 00", 5m, -300, 100, false),
            ("derman-eczane", "Bursa Derman Eczanesi", KurumTuru.Eczane, "Bursa", "0224 271 30 30", 4m, -300, 120, true)
        };

        var kurumlar = new Dictionary<string, Kurum>();
        foreach (var kt in kurumTanimlari)
        {
            var kurum = new Kurum
            {
                Ad = kt.Ad,
                Tur = kt.Tur,
                Sehir = kt.Sehir,
                Telefon = kt.Telefon,
                IndirimOrani = kt.Indirim,
                SozlesmeBaslangic = today.AddDays(kt.BasGun),
                SozlesmeBitis = kt.BitisGun.HasValue ? today.AddDays(kt.BitisGun.Value) : null,
                Aktif = kt.Aktif
            };
            kurumlar[kt.Anahtar] = kurum;
            db.Kurumlar.Add(kurum);
        }

        // --- 3) Ürünler ve ürün teminatları ---
        var urunTanimlari = new UrunTanimi[]
        {
            new("TSS-01", "Tamamlayıcı Sağlık Sigortası Standart", UrunTuru.TamamlayiciSaglik,
                "Hastane yatarak ve ayakta tedavi giderlerini karşılayan temel tamamlayıcı sağlık paketi.", 6500m,
                new[]
                {
                    K("YATARAK", 150000m, 0m, 30, "Estetik amaçlı işlemler"),
                    K("AYAKTA", 75000m, 20m, 15, "Kronik rahatsızlık takipleri"),
                    K("DIS", 15000m, 0m, 90, "Ortodonti tedavisi"),
                    K("CHECKUP", 8000m, 0m, 90),
                    K("AMBULANS", null, 0m, 0)
                }),
            new("TSS-02", "Tamamlayıcı Sağlık Sigortası Plus", UrunTuru.TamamlayiciSaglik,
                "Geniş limitli yatarak ve ayakta tedavi, doğum ve diş teminatları içeren kapsamlı paket.", 9800m,
                new[]
                {
                    K("YATARAK", 300000m, 0m, 30, "Estetik amaçlı işlemler"),
                    K("AYAKTA", 150000m, 10m, 15, "Kozmetik dermatoloji"),
                    K("DIS", 40000m, 0m, 60, "Ortodonti tedavisi"),
                    K("DOGUM", 35000m, 0m, 300, "Gebelikte 12. haftadan sonra başlayanlar"),
                    K("CHECKUP", 15000m, 0m, 60),
                    K("FIZIK", 30000m, 10m, 30),
                    K("GOZLUK", 5000m, 0m, 90),
                    K("AMBULANS", null, 0m, 0)
                }),
            new("OSS-01", "Özel Sağlık Sigortası Bireysel", UrunTuru.OzelSaglik,
                "Limitsiz yatarak tedavi ve geniş ayakta tedavi güvencesi sunan bireysel özel sağlık poliçesi.", 28000m,
                new[]
                {
                    K("YATARAK", null, 0m, 30, "Estetik ve deneysel tedaviler"),
                    K("AYAKTA", 300000m, 10m, 15, "Kozmetik dermatoloji"),
                    K("YOGUNBAKIM", null, 0m, 0),
                    K("ONKOLOJI", null, 0m, 30),
                    K("AMBULANS", null, 0m, 0),
                    K("CHECKUP", 25000m, 0m, 60),
                    K("FIZIK", 100000m, 10m, 30),
                    K("PSIKIYATRI", 50000m, 20m, 90),
                    K("YURTDISI", 500000m, 20m, 30, "Yurt dışı tedavi ön onayı zorunludur")
                }),
            new("OSS-02", "Özel Sağlık Sigortası Aile", UrunTuru.OzelSaglik,
                "Aile bireylerini de kapsayan; doğum, diş ve gözlük teminatları eklenmiş geniş özel sağlık paketi.", 45000m,
                new[]
                {
                    K("YATARAK", null, 0m, 30, "Estetik ve deneysel tedaviler"),
                    K("AYAKTA", 400000m, 10m, 15, "Kozmetik dermatoloji"),
                    K("YOGUNBAKIM", null, 0m, 0),
                    K("ONKOLOJI", null, 0m, 30),
                    K("DOGUM", 200000m, 0m, 300, "Gebelikte 12. haftadan sonra başlayanlar"),
                    K("DIS", 100000m, 0m, 60, "Ortodonti tedavisi"),
                    K("CHECKUP", 40000m, 0m, 60),
                    K("FIZIK", 150000m, 10m, 30),
                    K("PSIKIYATRI", 75000m, 20m, 90),
                    K("GOZLUK", 10000m, 0m, 90),
                    K("AMBULANS", null, 0m, 0)
                }),
            new("YAT-01", "Yatarak Tedavi Paketi", UrunTuru.YatarakTedavi,
                "Hastane yatışı, yoğun bakım ve onkoloji tedavilerine odaklanan ekonomik paket.", 12500m,
                new[]
                {
                    K("YATARAK", 500000m, 0m, 30, "Estetik amaçlı işlemler"),
                    K("YOGUNBAKIM", 250000m, 0m, 0),
                    K("ONKOLOJI", 300000m, 0m, 30),
                    K("AMBULANS", null, 0m, 0)
                }),
            new("AYK-01", "Ayakta Tedavi Paketi", UrunTuru.AyaktaTedavi,
                "Poliklinik, diş, gözlük ve check-up giderlerini karşılayan ayakta tedavi paketi.", 7500m,
                new[]
                {
                    K("AYAKTA", 100000m, 15m, 15, "Kronik rahatsızlık takipleri"),
                    K("DIS", 20000m, 0m, 90, "Ortodonti tedavisi"),
                    K("CHECKUP", 10000m, 0m, 90),
                    K("FIZIK", 25000m, 10m, 30),
                    K("GOZLUK", 4000m, 0m, 90)
                })
        };

        var urunler = new Dictionary<string, Urun>();
        foreach (var ut in urunTanimlari)
        {
            var urun = new Urun
            {
                Kod = ut.Kod,
                Ad = ut.Ad,
                Tur = ut.Tur,
                Aciklama = ut.Aciklama,
                Aktif = true
            };
            urunler[ut.Kod] = urun;
            db.Urunler.Add(urun);

            foreach (var k in ut.Kapsamlar)
            {
                db.UrunTeminatlari.Add(new UrunTeminati
                {
                    Urun = urun,
                    Teminat = teminatlar[k.Kod],
                    Limit = k.Limit,
                    KatilimPayiOrani = k.Katilim,
                    BeklemeSuresiGun = k.Bekleme,
                    Istisnalar = k.Istisna
                });
            }
        }

        await db.SaveChangesAsync();

        // --- 4) Tarifeler ve vergiler ---
        var yasBantlari = new (int Min, int Max, decimal Katsayi)[]
        {
            (0, 17, 0.55m), (18, 30, 0.80m), (31, 40, 1.00m),
            (41, 50, 1.35m), (51, 60, 1.85m), (61, 99, 2.60m)
        };
        var gruplar = new (TarifeGrubu Grup, decimal Katsayi)[]
        {
            (TarifeGrubu.Bireysel, 1.00m), (TarifeGrubu.Aile, 1.45m), (TarifeGrubu.Kurumsal, 0.85m)
        };

        var tarifeler = new List<TarifeSatiri>();
        foreach (var ut in urunTanimlari)
        {
            var urun = urunler[ut.Kod];
            foreach (var (grup, grupKatsayi) in gruplar)
            {
                foreach (var (min, max, yasKatsayi) in yasBantlari)
                {
                    var tarife = new TarifeSatiri
                    {
                        UrunId = urun.Id,
                        Grup = grup,
                        YasMin = min,
                        YasMax = max,
                        YillikPrim = Math.Round(ut.TabanPrim * grupKatsayi * yasKatsayi / 10m) * 10m,
                        GecerliBaslangic = today.AddYears(-3)
                    };
                    tarifeler.Add(tarife);
                    db.Tarifeler.Add(tarife);
                }
            }
        }

        var vergiTanimlari = new (string Ad, decimal Oran, string? UrunKod)[]
        {
            ("BSMV", 5.00m, null),
            ("Güvence Hesabı Katkısı", 0.50m, null),
            ("Özel Sağlık Katkısı", 2.00m, "OSS-01"),
            ("Özel Sağlık Katkısı", 2.00m, "OSS-02")
        };

        var vergiler = new List<VergiParametresi>();
        foreach (var (ad, oran, urunKod) in vergiTanimlari)
        {
            var vergi = new VergiParametresi
            {
                Ad = ad,
                Oran = oran,
                UrunId = urunKod == null ? null : urunler[urunKod].Id,
                Aktif = true,
                GecerliBaslangic = today.AddYears(-3)
            };
            vergiler.Add(vergi);
            db.Vergiler.Add(vergi);
        }

        // --- 5) Müşteriler ---
        var musteriTanimlari = new MusteriTanimi[]
        {
            new("Ayşe", "Yılmaz", new DateTime(1988, 4, 12), "0532 418 26 71", "ayse.yilmaz@example.com", "Kadıköy, İstanbul"),
            new("Mehmet", "Demir", new DateTime(1979, 9, 3), "0533 215 74 90", "mehmet.demir@example.com", "Çankaya, Ankara"),
            new("Zeynep", "Kaya", new DateTime(1992, 1, 25), "0555 342 18 63", "zeynep.kaya@example.com", "Bornova, İzmir"),
            new("Emre", "Şahin", new DateTime(1985, 6, 18), "0530 761 42 08", "emre.sahin@example.com", "Nilüfer, Bursa"),
            new("Elif", "Çelik", new DateTime(1990, 11, 7), "0542 908 35 27", "elif.celik@example.com", "Muratpaşa, Antalya"),
            new("Murat", "Yıldız", new DateTime(1974, 2, 14), "0532 604 87 19", "murat.yildiz@example.com", "Ataşehir, İstanbul"),
            new("Selin", "Aydın", new DateTime(1996, 8, 30), "0505 273 61 84", "selin.aydin@example.com", "Odunpazarı, Eskişehir"),
            new("Can", "Arslan", new DateTime(1982, 12, 5), "0537 841 29 50", "can.arslan@example.com", "Keçiören, Ankara"),
            new("Deniz", "Koç", new DateTime(1993, 3, 21), "0553 190 46 72", "deniz.koc@example.com", "Karşıyaka, İzmir"),
            new("Fatma", "Öztürk", new DateTime(1968, 7, 9), "0532 335 92 14", "fatma.ozturk@example.com", "Selçuklu, Konya"),
            new("Burak", "Güneş", new DateTime(1998, 10, 17), "0544 620 73 05", "burak.gunes@example.com", "Üsküdar, İstanbul"),
            new("Merve", "Doğan", new DateTime(1991, 5, 28), "0507 418 56 39", "merve.dogan@example.com", "Seyhan, Adana"),
            new("Hakan", "Aksoy", new DateTime(1977, 1, 11), "0535 706 24 81", "hakan.aksoy@example.com", "Melikgazi, Kayseri"),
            new("Ceren", "Polat", new DateTime(2000, 9, 19), "0554 815 37 62", "ceren.polat@example.com", "Beşiktaş, İstanbul"),
            new("Gizem", "Kurt", new DateTime(1994, 2, 23), "0530 224 17 86", "gizem.kurt@example.com", "Konak, İzmir"),
            new("Onur", "Özdemir", new DateTime(1981, 7, 14), "0533 648 92 31", "onur.ozdemir@example.com", "Nilüfer, Bursa"),
            new("Ebru", "Kaplan", new DateTime(1989, 12, 2), "0555 173 64 29", "ebru.kaplan@example.com", "Çankaya, Ankara"),
            new("Serkan", "Bulut", new DateTime(1976, 4, 26), "0542 807 35 18", "serkan.bulut@example.com", "Kadıköy, İstanbul"),
            new("Melis", "Erdoğan", new DateTime(1997, 6, 9), "0505 962 48 73", "melis.erdogan@example.com", "Buca, İzmir"),
            new("Tolga", "Şimşek", new DateTime(1984, 11, 18), "0537 519 73 26", "tolga.simsek@example.com", "Yıldırım, Bursa")
        };

        var musteriler = new List<Musteri>();
        for (int i = 0; i < musteriTanimlari.Length; i++)
        {
            var mt = musteriTanimlari[i];
            var m = new Musteri
            {
                TcKimlikNo = TcUret(100 + i * 37),
                Ad = mt.Ad,
                Soyad = mt.Soyad,
                DogumTarihi = mt.Dogum,
                Telefon = mt.Telefon,
                Email = mt.Email,
                Adres = mt.Adres,
                KayitTarihi = today.AddDays(-450 + i * 25)
            };
            musteriler.Add(m);
            db.Musteriler.Add(m);
        }

        await db.SaveChangesAsync();

        // --- 5b) Sağlık beyanları ---
        var saglikTanimlari = new (int MusteriIdx, int BoyCm, decimal KiloKg, bool Sigara, bool Kronik, bool Ilac, bool Ameliyat, bool Alerji, bool Aile, string? Aciklama)[]
        {
            (0, 165, 62.0m, false, false, false, true, false, true, "Geçirilmiş apandisit ameliyatı"),
            (1, 178, 92.0m, false, true, true, false, false, true, "Hipertansiyon ve düzenli ilaç kullanımı"),
            (2, 170, 58.0m, false, false, false, false, false, false, null),
            (3, 182, 84.0m, true, false, false, false, false, true, "Ailede kalp hastalığı öyküsü"),
            (4, 160, 54.0m, false, false, false, false, true, false, "Mevsimsel polen alerjisi"),
            (5, 175, 96.0m, true, true, true, true, true, true, "Diyabet, hipertansiyon ve geçirilmiş kalp ameliyatı"),
            (6, 168, 60.0m, false, false, false, false, false, false, null),
            (7, 180, 88.0m, true, false, false, true, false, false, "Geçirilmiş diz ameliyatı"),
            (8, 172, 64.0m, false, false, false, false, false, true, "Ailede tiroid hastalığı öyküsü"),
            (9, 158, 78.0m, false, true, true, false, false, true, "Tip 2 diyabet ve düzenli ilaç kullanımı"),
            (10, 185, 78.0m, true, false, false, false, false, false, null),
            (11, 166, 57.5m, false, false, false, false, true, false, "Toz alerjisi"),
            (12, 176, 90.0m, false, true, false, true, false, true, "Kardiyoloji takibi, geçirilmiş anjiyografi"),
            (13, 164, 55.0m, false, false, false, false, false, false, null),
            (14, 169, 61.0m, false, false, false, false, false, true, "Ailede diyabet öyküsü"),
            (15, 181, 86.0m, true, false, false, false, false, false, null),
            (16, 162, 66.0m, false, false, false, false, true, false, "Kedi alerjisi"),
            (17, 179, 83.0m, false, true, true, false, false, true, "Yüksek kolesterol takibi")
        };

        foreach (var st in saglikTanimlari)
        {
            db.SaglikBeyanlari.Add(new SaglikBeyani
            {
                MusteriId = musteriler[st.MusteriIdx].Id,
                BoyCm = st.BoyCm,
                KiloKg = st.KiloKg,
                SigaraKullaniyor = st.Sigara,
                KronikHastalikVar = st.Kronik,
                DuzenliIlacKullaniyor = st.Ilac,
                GecirilmisAmeliyatVar = st.Ameliyat,
                AlerjiVar = st.Alerji,
                AileGecmisiVar = st.Aile,
                Aciklama = st.Aciklama,
                GuncellemeTarihi = today.AddDays(-5 - st.MusteriIdx * 4)
            });
        }

        await db.SaveChangesAsync();

        // --- 6) Poliçeler, aile bireyleri, hasarlar, zeyiller ---
        var kapsamlar = urunTanimlari.ToDictionary(
            ut => ut.Kod,
            ut => ut.Kapsamlar.Select(k => (
                Teminat: teminatlar[k.Kod],
                k.Limit,
                k.Katilim,
                k.Bekleme,
                k.Istisna)).ToList());

        var sayaclar = new Dictionary<string, int>();
        string NoUret(string onek, DateTime tarih)
        {
            string anahtar = $"{onek}-{tarih.Year}";
            sayaclar[anahtar] = sayaclar.GetValueOrDefault(anahtar) + 1;
            return $"{anahtar}-{sayaclar[anahtar]:D5}";
        }

        int YasHesapla(DateTime dogum, DateTime tarih)
        {
            int yas = tarih.Year - dogum.Year;
            if (dogum.Date > tarih.AddYears(-yas)) yas--;
            return Math.Max(0, yas);
        }

        PrimHesabi PrimHesapla(Urun urun, DateTime dogum, DateTime baslangic)
        {
            int yas = YasHesapla(dogum, baslangic);
            var tarife = tarifeler.FirstOrDefault(t =>
                t.UrunId == urun.Id && t.Grup == TarifeGrubu.Bireysel
                && t.YasMin <= yas && t.YasMax >= yas
                && t.GecerliBaslangic <= baslangic);
            decimal net = tarife?.YillikPrim ?? 0m;
            decimal oran = vergiler
                .Where(v => v.Aktif && (v.UrunId == null || v.UrunId == urun.Id) && v.GecerliBaslangic <= baslangic)
                .Sum(v => v.Oran);
            decimal vergi = Math.Round(net * oran / 100m, 2, MidpointRounding.AwayFromZero);
            return new PrimHesabi { NetPrim = net, VergiTutari = vergi, ToplamPrim = net + vergi };
        }

        var policeler = new Dictionary<string, Police>();
        int aileSayac = 0;

        Police Pol(string anahtar, int musteriIdx, string urunKod, int basGun, int bitGun,
            PoliceDurumu durum = PoliceDurumu.Bagli,
            DateTime? iptalTarihi = null,
            IptalYontemi? iptalYontemi = null,
            string? iptalNedeni = null)
        {
            var musteri = musteriler[musteriIdx];
            var urun = urunler[urunKod];
            var bas = today.AddDays(basGun);
            var bit = today.AddDays(bitGun);
            var hesap = PrimHesapla(urun, musteri.DogumTarihi, bas);

            var p = new Police
            {
                PoliceNo = NoUret(durum == PoliceDurumu.Teklif ? "TK" : "PL", bas),
                Musteri = musteri,
                MusteriId = musteri.Id,
                UrunId = urun.Id,
                TanzimTarihi = durum == PoliceDurumu.Teklif ? today : bas.AddDays(-1),
                BaslangicTarihi = bas,
                BitisTarihi = bit,
                NetPrim = hesap.NetPrim,
                VergiTutari = hesap.VergiTutari,
                Prim = hesap.ToplamPrim,
                Durum = durum
            };

            foreach (var k in kapsamlar[urunKod])
            {
                p.Teminatlar.Add(new PoliceTeminati
                {
                    TeminatId = k.Teminat.Id,
                    TeminatAdi = k.Teminat.Ad,
                    Limit = k.Limit,
                    KatilimPayiOrani = k.Katilim,
                    BeklemeSuresiGun = k.Bekleme,
                    Istisnalar = k.Istisna,
                    Aktif = true,
                    EklenmeTarihi = bas
                });
            }

            if (durum == PoliceDurumu.Iptal && iptalTarihi.HasValue && iptalYontemi.HasValue)
            {
                int toplamGun = Math.Max(1, (bit.Date - bas.Date).Days);
                int gecenGun = Math.Max(1, (iptalTarihi.Value.Date - bas.Date).Days);
                decimal kazanilan;
                if (iptalYontemi == IptalYontemi.GunEsasli)
                {
                    kazanilan = Math.Round(p.Prim * gecenGun / toplamGun, 2, MidpointRounding.AwayFromZero);
                }
                else
                {
                    var oranSatiri = kisaDonemler.FirstOrDefault(r => gecenGun <= r.Gun);
                    decimal oran = oranSatiri.Gun == 0 ? 100m : oranSatiri.Oran;
                    kazanilan = Math.Round(p.Prim * oran / 100m, 2, MidpointRounding.AwayFromZero);
                }

                p.IptalTarihi = iptalTarihi.Value.Date;
                p.IptalNedeni = iptalNedeni;
                p.IptalHesapYontemi = iptalYontemi;
                p.KazanilanPrim = kazanilan;
                p.IadeTutari = Math.Max(0m, Math.Round(p.Prim - kazanilan, 2, MidpointRounding.AwayFromZero));
            }

            db.Policeler.Add(p);
            policeler[anahtar] = p;
            return p;
        }

        void AileEkle(Police p, Yakinlik yakinlik, string ad, string soyad, DateTime dogum)
        {
            p.AileBireyleri.Add(new AileBireyi
            {
                TcKimlikNo = TcUret(2000 + aileSayac++ * 29),
                Ad = ad,
                Soyad = soyad,
                DogumTarihi = dogum,
                Yakinlik = yakinlik
            });
        }

        void HasarEkle(Police p, int gunFarki, string aciklama, decimal tutar, HasarDurumu durum, string? teminatKodu = null)
        {
            PoliceTeminati? teminat = teminatKodu == null
                ? null
                : p.Teminatlar.FirstOrDefault(t => t.TeminatId == teminatlar[teminatKodu].Id);

            p.Hasarlar.Add(new Hasar
            {
                HasarTarihi = today.AddDays(gunFarki),
                Aciklama = aciklama,
                Tutar = tutar,
                Durum = durum,
                PoliceTeminati = teminat
            });
        }

        // Aktif poliçeler
        var pA = Pol("a", 0, "TSS-02", -350, 15);
        var pB = Pol("b", 1, "OSS-02", -338, 27);
        var pC = Pol("c", 2, "OSS-01", -300, 65);
        var pD = Pol("d", 3, "TSS-01", -250, 115);
        var pE = Pol("e", 4, "YAT-01", -200, 165);
        var pF = Pol("f", 5, "OSS-02", -100, 265);
        var pG = Pol("g", 6, "AYK-01", -70, 295);
        var pH = Pol("h", 7, "TSS-02", -30, 335);
        var pI = Pol("i", 8, "OSS-01", -20, 345);
        var pJ = Pol("j", 9, "YAT-01", -10, 355);

        // Süresi dolmuş (yenileme bekleyen) poliçeler
        var pK = Pol("k", 10, "TSS-01", -370, -5);
        var pL = Pol("l", 11, "AYK-01", -380, -15);

        // Yenileme zinciri
        var pMEski = Pol("m-eski", 12, "OSS-01", -530, -165, PoliceDurumu.Yenilendi);
        var pMYeni = Pol("m-yeni", 12, "OSS-01", -165, 200);
        var pNEski = Pol("n-eski", 13, "TSS-01", -680, -315, PoliceDurumu.Yenilendi);
        var pNYeni = Pol("n-yeni", 13, "TSS-02", -315, 50);

        // İptal edilmiş poliçeler
        var pO = Pol("o", 5, "AYK-01", -180, 185, PoliceDurumu.Iptal,
            today.AddDays(-120), IptalYontemi.GunEsasli, "Müşteri talebi");
        var pP = Pol("p", 4, "TSS-01", -150, 215, PoliceDurumu.Iptal,
            today.AddDays(-100), IptalYontemi.KisaDonemTarifesi, "Başka sigortacıya geçiş");

        // Teklifler
        var pQ1 = Pol("q1", 2, "OSS-02", 10, 375, PoliceDurumu.Teklif);
        var pQ2 = Pol("q2", 7, "TSS-02", 5, 370, PoliceDurumu.Teklif);

        // Ek aktif poliçeler
        var pR = Pol("r", 14, "OSS-01", -180, 185);
        var pS = Pol("s", 15, "TSS-02", -120, 245);
        var pT = Pol("t", 16, "OSS-02", -280, 85);
        var pU = Pol("u", 17, "YAT-01", -240, 125);
        var pV = Pol("v", 18, "AYK-01", -95, 270);
        var pW = Pol("w", 19, "OSS-01", -60, 305);
        var pX = Pol("x", 15, "TSS-01", -20, 345);
        var pAA = Pol("aa", 14, "TSS-01", -350, 15);

        // Süresi dolmuş ek poliçe ve ek teklif
        var pY = Pol("y", 18, "OSS-02", -400, -35);
        var pZ = Pol("z", 16, "OSS-01", 8, 373, PoliceDurumu.Teklif);

        // Aile bireyleri
        AileEkle(pA, Yakinlik.Es, "Kerem", "Yılmaz", new DateTime(1986, 3, 15));
        AileEkle(pA, Yakinlik.Cocuk, "Elif", "Yılmaz", new DateTime(2015, 6, 22));

        AileEkle(pB, Yakinlik.Es, "Fatma", "Demir", new DateTime(1981, 10, 8));
        AileEkle(pB, Yakinlik.Cocuk, "Ali", "Demir", new DateTime(2010, 2, 11));
        AileEkle(pB, Yakinlik.Cocuk, "Zeynep", "Demir", new DateTime(2014, 7, 30));

        AileEkle(pD, Yakinlik.Es, "Seda", "Şahin", new DateTime(1987, 1, 19));
        AileEkle(pF, Yakinlik.Es, "Nermin", "Yıldız", new DateTime(1976, 4, 27));
        AileEkle(pH, Yakinlik.Es, "Derya", "Arslan", new DateTime(1984, 8, 3));
        AileEkle(pH, Yakinlik.Cocuk, "Mert", "Arslan", new DateTime(2018, 11, 12));

        AileEkle(pMEski, Yakinlik.Es, "Leyla", "Aksoy", new DateTime(1979, 5, 6));
        AileEkle(pMYeni, Yakinlik.Es, "Leyla", "Aksoy", new DateTime(1979, 5, 6));

        AileEkle(pS, Yakinlik.Es, "Derya", "Özdemir", new DateTime(1983, 5, 17));
        AileEkle(pT, Yakinlik.Es, "Kaan", "Kaplan", new DateTime(1987, 9, 12));
        AileEkle(pT, Yakinlik.Cocuk, "Ada", "Kaplan", new DateTime(2016, 4, 3));
        AileEkle(pV, Yakinlik.Cocuk, "Mira", "Erdoğan", new DateTime(2020, 8, 21));

        // Zeyil örnekleri
        var pAZeyilTarih = today.AddDays(-230);
        pA.Teminatlar.Add(new PoliceTeminati
        {
            TeminatId = teminatlar["YURTDISI"].Id,
            TeminatAdi = "Yurt Dışı Tedavi",
            Limit = 500000m,
            KatilimPayiOrani = 20m,
            BeklemeSuresiGun = 30,
            Istisnalar = "Yurt dışı tedavi ön onayı zorunludur",
            Aktif = true,
            EklenmeTarihi = pAZeyilTarih
        });
        pA.Prim += 3500m;
        pA.Zeyiller.Add(new Zeyil
        {
            ZeyilNo = 1,
            Tur = ZeyilTuru.TeminatEkleme,
            YururlukTarihi = pAZeyilTarih,
            Aciklama = "Yurt dışı tedavi teminatı eklendi",
            PrimFarki = 3500m,
            OlusturmaTarihi = pAZeyilTarih.AddDays(-1)
        });

        var pDZeyilTarih = today.AddDays(-160);
        var pDDis = pD.Teminatlar.First(t => t.TeminatId == teminatlar["DIS"].Id);
        pDDis.Aktif = false;
        pDDis.CikarilmaTarihi = pDZeyilTarih;
        pD.Prim -= 750m;
        pD.Zeyiller.Add(new Zeyil
        {
            ZeyilNo = 1,
            Tur = ZeyilTuru.TeminatCikarma,
            YururlukTarihi = pDZeyilTarih,
            Aciklama = "Diş tedavisi teminatı poliçeden çıkarıldı",
            PrimFarki = -750m,
            OlusturmaTarihi = pDZeyilTarih.AddDays(-1)
        });

        var pHZeyilTarih = today.AddDays(-20);
        pH.Prim += 900m;
        pH.Zeyiller.Add(new Zeyil
        {
            ZeyilNo = 1,
            Tur = ZeyilTuru.SigortaliEkleme,
            YururlukTarihi = pHZeyilTarih,
            Aciklama = "Yeni doğan çocuk sigortalıya eklendi",
            PrimFarki = 900m,
            OlusturmaTarihi = pHZeyilTarih.AddDays(-1)
        });

        // Hasar örnekleri (teminat bazlı)
        HasarEkle(pA, -120, "Yatarak tedavi — apandisit ameliyatı", 18500m, HasarDurumu.Odendi, "YATARAK");
        HasarEkle(pB, -80, "Acil servis ve görüntüleme tetkikleri", 12400m, HasarDurumu.Onaylandi, "AYAKTA");
        HasarEkle(pC, -20, "Ayakta tedavi — dahiliye muayenesi", 3250m, HasarDurumu.Beklemede, "AYAKTA");
        HasarEkle(pD, -150, "Estetik işlem (teminat dışı)", 9800m, HasarDurumu.Reddedildi);
        HasarEkle(pE, -60, "Bel fıtığı ameliyatı", 22000m, HasarDurumu.Odendi, "YATARAK");
        HasarEkle(pF, -45, "Fizik tedavi seansları", 7600m, HasarDurumu.Onaylandi, "FIZIK");
        HasarEkle(pG, -25, "Göz muayenesi ve poliklinik tetkikleri", 1850m, HasarDurumu.Odendi, "AYAKTA");
        HasarEkle(pH, -10, "Çocuk acil — yüksek ateş", 5400m, HasarDurumu.Beklemede, "AYAKTA");
        HasarEkle(pK, -200, "Mide endoskopisi", 14300m, HasarDurumu.Odendi, "YATARAK");
        HasarEkle(pMEski, -300, "Kardiyoloji anjiyografi", 31000m, HasarDurumu.Odendi, "ONKOLOJI");
        HasarEkle(pL, -120, "Check-up paketi (bekleme süresi)", 4200m, HasarDurumu.Reddedildi);
        HasarEkle(pNYeni, -30, "Kadın doğum muayenesi", 6700m, HasarDurumu.Beklemede, "AYAKTA");
        HasarEkle(pC, -100, "Yıllık check-up paketi", 4500m, HasarDurumu.Odendi, "CHECKUP");
        HasarEkle(pD, -60, "Ortopedi muayenesi ve tetkikler", 4300m, HasarDurumu.Onaylandi, "AYAKTA");
        HasarEkle(pR, -20, "Kadın doğum muayenesi ve tetkikler", 4800m, HasarDurumu.Onaylandi, "AYAKTA");
        HasarEkle(pS, -50, "Fizik tedavi seansları", 9200m, HasarDurumu.Odendi, "FIZIK");
        HasarEkle(pT, -15, "Acil servis ve görüntüleme tetkikleri", 15600m, HasarDurumu.Beklemede, "AYAKTA");
        HasarEkle(pU, -45, "Ortopedi ameliyatı", 34500m, HasarDurumu.Odendi, "YATARAK");
        HasarEkle(pV, -30, "Diş dolgusu ve kanal tedavisi", 3900m, HasarDurumu.Onaylandi, "DIS");
        HasarEkle(pV, -8, "Ayakta tedavi — dahiliye muayenesi", 1450m, HasarDurumu.Beklemede, "AYAKTA");
        HasarEkle(pW, -5, "Ayakta tedavi — kardiyoloji muayenesi", 2800m, HasarDurumu.Onaylandi, "AYAKTA");
        HasarEkle(pX, -5, "Poliklinik muayenesi", 2100m, HasarDurumu.Beklemede, "AYAKTA");
        HasarEkle(pY, -120, "Fizik tedavi seansları (yenileme bekliyor)", 5400m, HasarDurumu.Reddedildi);
        HasarEkle(pAA, -70, "Ayakta tedavi — gastroenteroloji muayenesi", 3900m, HasarDurumu.Odendi, "AYAKTA");

        // Ödeme planları (taksit sayısı, tahsil edilmiş taksit adedi)
        var odemeAyarlari = new (Police Police, int Taksit, int Odenen)[]
        {
            (pA, 12, 10), (pB, 12, 9), (pC, 6, 6), (pD, 4, 2), (pE, 3, 3),
            (pF, 6, 2), (pG, 4, 1), (pH, 6, 0), (pI, 12, 1), (pJ, 1, 0),
            (pK, 1, 1), (pL, 1, 1),
            (pMEski, 1, 1), (pMYeni, 12, 4), (pNEski, 1, 1), (pNYeni, 12, 11),
            (pO, 1, 1), (pP, 1, 1), (pQ1, 3, 0), (pQ2, 6, 0),
            (pR, 12, 5), (pS, 12, 3), (pT, 12, 8), (pU, 12, 6), (pV, 6, 2),
            (pW, 4, 1), (pX, 12, 1), (pY, 1, 1), (pZ, 3, 0), (pAA, 12, 11)
        };

        foreach (var (police, taksit, odenen) in odemeAyarlari)
        {
            var plan = OdemeService.PlanOlustur(taksit, police.BaslangicTarihi, police.Prim);
            foreach (var o in plan.Take(odenen))
            {
                o.OdendiMi = true;
                o.OdemeTarihi = o.VadeTarihi.Date >= today ? today : o.VadeTarihi.Date.AddDays(2);
            }
            police.Odemeler.AddRange(plan);
        }

        await db.SaveChangesAsync();

        // Yenileme bağlantıları
        policeler["m-yeni"].OncekiPoliceId = policeler["m-eski"].Id;
        policeler["n-yeni"].OncekiPoliceId = policeler["n-eski"].Id;
        await db.SaveChangesAsync();

        // --- 7) Provizyon (ön onay) kayıtları ---
        Provizyon ProvEkle(Police p, string teminatKodu, string? kurumAnahtari,
            int talepGun, int bitisGun, decimal tahmini, ProvizyonDurumu durum,
            decimal? onaylanan, string aciklama)
        {
            var teminat = p.Teminatlar.First(t => t.TeminatId == teminatlar[teminatKodu].Id);
            var provizyon = new Provizyon
            {
                ProvizyonNo = NoUret("PRV", today.AddDays(talepGun)),
                PoliceId = p.Id,
                PoliceTeminatiId = teminat.Id,
                KurumId = kurumAnahtari == null ? null : kurumlar[kurumAnahtari].Id,
                TalepTarihi = today.AddDays(talepGun),
                GecerlilikBitis = today.AddDays(bitisGun),
                TahminiTutar = tahmini,
                OnaylananTutar = onaylanan,
                Durum = durum,
                Aciklama = aciklama
            };
            db.Provizyonlar.Add(provizyon);
            return provizyon;
        }

        ProvEkle(pA, "AYAKTA", "acibadem", -5, 5, 4500m, ProvizyonDurumu.Onaylandi, 4000m, "Göz muayenesi ve tetkik ön onayı");
        ProvEkle(pA, "YATARAK", "acibadem", 0, 20, 12000m, ProvizyonDurumu.Beklemede, null, "Acil cerrahi ön onay talebi");
        ProvEkle(pB, "YATARAK", "hacettepe", -3, 20, 25000m, ProvizyonDurumu.Onaylandi, 22000m, "Kardiyoloji yatış ön onayı");
        ProvEkle(pC, "FIZIK", "ege", -10, 3, 8500m, ProvizyonDurumu.Onaylandi, 8500m, "Fizik tedavi seans ön onayı");
        ProvEkle(pC, "CHECKUP", "ege", 0, 15, 6000m, ProvizyonDurumu.Beklemede, null, "Yıllık check-up ön onay talebi");
        ProvEkle(pD, "YATARAK", "medicalpark", -15, 1, 30000m, ProvizyonDurumu.Onaylandi, 28000m, "Bel fıtığı cerrahi ön onayı");
        ProvEkle(pD, "AYAKTA", "medicalpark", -1, 16, 3600m, ProvizyonDurumu.Beklemede, null, "Ayakta tedavi ön onay talebi");
        ProvEkle(pE, "YATARAK", "antalya-yasam", -40, -25, 15000m, ProvizyonDurumu.Reddedildi, null, "Estetik amaçlı yatış talebi (teminat dışı)");
        ProvEkle(pF, "FIZIK", "acibadem", 0, 20, 12000m, ProvizyonDurumu.Beklemede, null, "Fizik tedavi seans ön onay talebi");
        ProvEkle(pNYeni, "AYAKTA", "acibadem", -2, 6, 5000m, ProvizyonDurumu.Onaylandi, 5000m, "Kadın doğum muayenesi ön onayı");
        ProvEkle(pG, "AYAKTA", "eskisehir-tip", -8, 10, 3200m, ProvizyonDurumu.Onaylandi, 3200m, "Dahiliye muayenesi ön onayı");
        ProvEkle(pH, "AYAKTA", "hacettepe", 0, 15, 4800m, ProvizyonDurumu.Beklemede, null, "Ayakta tedavi tetkik ön onay talebi");
        ProvEkle(pI, "AYAKTA", "ege", -1, 4, 6200m, ProvizyonDurumu.Onaylandi, 6000m, "Ayakta tedavi ön onayı");
        ProvEkle(pMYeni, "AYAKTA", "kayseri-sehir", -25, 12, 7500m, ProvizyonDurumu.Onaylandi, 7500m, "Kardiyoloji muayenesi ön onayı");
        ProvEkle(pMYeni, "FIZIK", "kayseri-sehir", -2, 18, 15000m, ProvizyonDurumu.Beklemede, null, "Fizik tedavi seans ön onay talebi");
        ProvEkle(pR, "AYAKTA", "ege", -6, 2, 3800m, ProvizyonDurumu.Onaylandi, 3500m, "Kadın doğum kontrol muayenesi ön onayı");
        ProvEkle(pS, "AYAKTA", "medicalpark", -4, 9, 5100m, ProvizyonDurumu.Onaylandi, 5100m, "Dahiliye muayene ve tetkik ön onayı");
        ProvEkle(pS, "DIS", "medicalpark", -1, 25, 6500m, ProvizyonDurumu.Beklemede, null, "Diş tedavisi ön onay talebi");
        ProvEkle(pT, "AYAKTA", "baskent", -12, 5, 18000m, ProvizyonDurumu.Onaylandi, 17500m, "Acil servis sonrası tetkik ön onayı");
        ProvEkle(pU, "YATARAK", "acibadem", -30, 7, 40000m, ProvizyonDurumu.Onaylandi, 40000m, "Ortopedi cerrahi ön onayı");
        ProvEkle(pV, "AYAKTA", "ege", -2, 15, 2900m, ProvizyonDurumu.Beklemede, null, "Ayakta tedavi ön onay talebi");
        ProvEkle(pW, "CHECKUP", "medicalpark", 0, 20, 5500m, ProvizyonDurumu.Beklemede, null, "Yıllık check-up ön onay talebi");
        ProvEkle(pX, "AYAKTA", "medicalpark", 0, 20, 3000m, ProvizyonDurumu.Beklemede, null, "Poliklinik muayenesi ön onay talebi");
        ProvEkle(pY, "AYAKTA", "ege", -60, -40, 9000m, ProvizyonDurumu.Reddedildi, null, "Süresi dolmuş poliçe dönemine ait eski talep");

        await db.SaveChangesAsync();

        return (musteriler.Count, policeler.Count);
    }

    private static string TcUret(int sira)
    {
        long taban = 100_000_000L + ((long)sira * 12_345_679L) % 800_000_000L;
        string dokuz = taban.ToString("D9");
        int[] d = dokuz.Select(c => c - '0').ToArray();

        int tekler = d[0] + d[2] + d[4] + d[6] + d[8];
        int ciftler = d[1] + d[3] + d[5] + d[7];
        int d10 = (((tekler * 7 - ciftler) % 10) + 10) % 10;
        int d11 = (d.Sum() + d10) % 10;
        string tc = dokuz + d10 + d11;

        if (!TcKimlikDogrulayici.Gecerlimi(tc))
            throw new InvalidOperationException("Geçerli T.C. Kimlik No üretilemedi.");

        return tc;
    }
}
