namespace SigortaApp.Models;

public class RaporOzeti
{
    public int MusteriSayisi { get; init; }
    public int ToplamPolice { get; init; }
    public int AktifPolice { get; init; }
    public int TeklifSayisi { get; init; }

    public decimal ToplamPrim { get; init; }
    public decimal TahsilEdilen { get; init; }
    public decimal BekleyenTahsilat { get; init; }
    public int GecikmisTaksit { get; init; }

    public decimal ToplamHasar { get; init; }
    public decimal OdenenHasar { get; init; }
    public int HasarSayisi { get; init; }
    public int AcikHasarSayisi { get; init; }

    public decimal HasarPrimOrani => ToplamPrim > 0
        ? Math.Round(ToplamHasar / ToplamPrim * 100m, 1)
        : 0m;
}

public class UrunRaporSatiri
{
    public int UrunId { get; init; }
    public string UrunKodu { get; init; } = "";
    public string UrunAdi { get; init; } = "";
    public string UrunTuru { get; init; } = "";
    public int PoliceSayisi { get; init; }
    public int AktifPolice { get; init; }
    public decimal Prim { get; init; }
    public decimal Tahsilat { get; init; }
    public decimal Hasar { get; init; }
    public int HasarSayisi { get; init; }

    public decimal HasarPrimOrani => Prim > 0
        ? Math.Round(Hasar / Prim * 100m, 1)
        : 0m;

    public string HasarPrimOraniMetni => $"%{HasarPrimOrani:0.0}";
}
