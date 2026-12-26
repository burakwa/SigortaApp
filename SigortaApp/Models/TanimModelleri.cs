namespace SigortaApp.Models;

public class PrimHesabi
{
    public decimal NetPrim { get; init; }
    public decimal VergiTutari { get; init; }
    public decimal ToplamPrim { get; init; }
    public decimal VergiOrani { get; init; }
    public string VergiDetayi { get; init; } = "";
    public bool TarifeBulundu { get; init; } = true;
}

public class TarifeGorunum
{
    public int Id { get; init; }
    public int UrunId { get; init; }
    public string UrunAdi { get; init; } = "";
    public string Grup { get; init; } = "";
    public string YasAraligi { get; init; } = "";
    public decimal YillikPrim { get; init; }
    public DateTime GecerliBaslangic { get; init; }
    public DateTime? GecerliBitis { get; init; }
    public string Gecerlilik { get; init; } = "";
}

public class VergiGorunum
{
    public int Id { get; init; }
    public string Ad { get; init; } = "";
    public decimal Oran { get; init; }
    public string Kapsam { get; init; } = "";
    public bool Aktif { get; init; }
    public string Durum { get; init; } = "";
}

public class KisaDonemGorunum
{
    public int Id { get; init; }
    public int MaxGun { get; init; }
    public decimal PrimOrani { get; init; }
}

public class VeriSayilari
{
    public int MusteriSayisi { get; init; }
    public int PoliceSayisi { get; init; }
    public int HasarSayisi { get; init; }
    public int ProvizyonSayisi { get; init; }
    public int ZeyilSayisi { get; init; }
    public int OdemeSayisi { get; init; }
    public int AileBireyiSayisi { get; init; }
    public int SaglikBeyaniSayisi { get; init; }
    public int UrunSayisi { get; init; }
    public int TeminatSayisi { get; init; }
    public int TarifeSayisi { get; init; }
    public int VergiSayisi { get; init; }
    public int KisaDonemSayisi { get; init; }
    public int KurumSayisi { get; init; }
    public int KullaniciSayisi { get; init; }
}
