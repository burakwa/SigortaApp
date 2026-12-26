namespace SigortaApp.Models;

public class Secenek
{
    public int Id { get; init; }
    public string Gorunum { get; init; } = "";
}

public class ZeyilSatiri
{
    public int Id { get; init; }
    public int PoliceId { get; init; }
    public string PoliceNo { get; init; } = "";
    public string MusteriAdSoyad { get; init; } = "";
    public int ZeyilNo { get; init; }
    public ZeyilTuru Tur { get; init; }
    public string TurMetni { get; init; } = "";
    public DateTime YururlukTarihi { get; init; }
    public string Aciklama { get; init; } = "";
    public decimal PrimFarki { get; init; }
    public string PrimFarkiMetni => PrimFarki >= 0 ? $"+{PrimFarki:N2} ₺" : $"{PrimFarki:N2} ₺";
}

public class PoliceTeminatiSatiri
{
    public int Id { get; init; }
    public string TeminatAdi { get; init; } = "";
    public string Limit { get; init; } = "";
    public string Kullanilan { get; init; } = "";
    public string Kalan { get; init; } = "";
    public string KatilimPayi { get; init; } = "";
    public string BeklemeSuresi { get; init; } = "";
    public string Istisnalar { get; init; } = "";
    public DateTime EklenmeTarihi { get; init; }
    public string Durum { get; init; } = "";
    public bool Aktif { get; init; }
}

public class TeminatSecenegi
{
    public int Id { get; init; }
    public string Gorunum { get; init; } = "";
    public decimal? Limit { get; init; }
    public decimal Kullanilan { get; init; }
    public int BeklemeSuresiGun { get; init; }
    public DateTime EklenmeTarihi { get; init; }

    public string BilgiMetni
    {
        get
        {
            string limit = Limit == null
                ? $"Limit: Limitsiz · Kullanılan: {Kullanilan:N2} ₺"
                : $"Limit: {Limit.Value:N2} ₺ · Kullanılan: {Kullanilan:N2} ₺ · Kalan: {Math.Max(0m, Limit.Value - Kullanilan):N2} ₺";
            string bekleme = BeklemeSuresiGun <= 0
                ? "Bekleme: Yok"
                : $"Bekleme: {BeklemeSuresiGun} gün (uygun tarih: {EklenmeTarihi.Date.AddDays(BeklemeSuresiGun):dd.MM.yyyy})";
            return $"{limit} · {bekleme}";
        }
    }
}

public class OdemeSatiri
{
    public int Id { get; init; }
    public int TaksitNo { get; init; }
    public DateTime VadeTarihi { get; init; }
    public decimal Tutar { get; init; }
    public bool OdendiMi { get; init; }
    public DateTime? OdemeTarihi { get; init; }
    public string Durum { get; init; } = "";
    public string OdemeTarihiMetni { get; init; } = "";
}

public class PoliceDetay
{
    public Police Police { get; init; } = null!;
    public Musteri Musteri { get; init; } = null!;
    public string UrunAdi { get; init; } = "";
    public string DurumMetni { get; init; } = "";
    public List<PoliceTeminatiSatiri> Teminatlar { get; init; } = new();
    public List<AileBireyi> AileBireyleri { get; init; } = new();
    public List<ZeyilSatiri> Zeyiller { get; init; } = new();
    public List<HasarSatiri> Hasarlar { get; init; } = new();
    public List<OdemeSatiri> Odemeler { get; init; } = new();

    public decimal OdenenTutar => Odemeler.Where(o => o.OdendiMi).Sum(o => o.Tutar);
    public decimal ToplamTaksitTutari => Odemeler.Sum(o => o.Tutar);
    public decimal KalanTaksitTutari => ToplamTaksitTutari - OdenenTutar;
    public int GecikmisTaksitSayisi => Odemeler.Count(o => !o.OdendiMi && o.VadeTarihi.Date < DateTime.Today);

    public int KalanGun
    {
        get
        {
            if (Police == null) return 0;
            return (Police.BitisTarihi.Date - DateTime.Today).Days;
        }
    }
}

public class IptalHesabi
{
    public DateTime IptalTarihi { get; init; }
    public IptalYontemi Yontem { get; init; }
    public int GecenGun { get; init; }
    public int ToplamGun { get; init; }
    public decimal BrutPrim { get; init; }
    public decimal KazanilanPrim { get; init; }
    public decimal IadeTutari { get; init; }
    public string Aciklama { get; init; } = "";
}
