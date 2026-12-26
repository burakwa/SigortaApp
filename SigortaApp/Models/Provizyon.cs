namespace SigortaApp.Models;

public class Provizyon
{
    public int Id { get; set; }
    public string ProvizyonNo { get; set; } = "";
    public int PoliceId { get; set; }
    public Police Police { get; set; } = null!;
    public int PoliceTeminatiId { get; set; }
    public PoliceTeminati PoliceTeminati { get; set; } = null!;
    public int? KurumId { get; set; }
    public Kurum? Kurum { get; set; }
    public DateTime TalepTarihi { get; set; } = DateTime.Today;
    public DateTime GecerlilikBitis { get; set; } = DateTime.Today.AddDays(15);
    public decimal TahminiTutar { get; set; }
    public decimal? OnaylananTutar { get; set; }
    public ProvizyonDurumu Durum { get; set; } = ProvizyonDurumu.Beklemede;
    public string Aciklama { get; set; } = "";
}

public class ProvizyonSatiri
{
    public int Id { get; init; }
    public string ProvizyonNo { get; init; } = "";
    public int PoliceId { get; init; }
    public string PoliceNo { get; init; } = "";
    public string MusteriAdSoyad { get; init; } = "";
    public string TeminatAdi { get; init; } = "";
    public string KurumAdi { get; init; } = "—";
    public DateTime TalepTarihi { get; init; }
    public DateTime GecerlilikBitis { get; init; }
    public decimal TahminiTutar { get; init; }
    public decimal? OnaylananTutar { get; init; }
    public string Durum { get; init; } = "";
    public ProvizyonDurumu DurumKodu { get; init; }
    public string Aciklama { get; init; } = "";
}
