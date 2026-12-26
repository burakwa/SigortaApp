namespace SigortaApp.Models;

public class SaglikBeyani
{
    public int Id { get; set; }
    public int MusteriId { get; set; }
    public Musteri Musteri { get; set; } = null!;

    public int BoyCm { get; set; } = 170;
    public decimal KiloKg { get; set; } = 70m;
    public bool SigaraKullaniyor { get; set; }
    public bool KronikHastalikVar { get; set; }
    public bool DuzenliIlacKullaniyor { get; set; }
    public bool GecirilmisAmeliyatVar { get; set; }
    public bool AlerjiVar { get; set; }
    public bool AileGecmisiVar { get; set; }
    public string? Aciklama { get; set; }
    public DateTime GuncellemeTarihi { get; set; } = DateTime.Now;

    public decimal Vki
    {
        get
        {
            if (BoyCm <= 0) return 0m;
            decimal boyM = BoyCm / 100m;
            return Math.Round(KiloKg / (boyM * boyM), 1, MidpointRounding.AwayFromZero);
        }
    }

    public string VkiKategorisi
    {
        get
        {
            if (Vki < 18.5m) return "Zayıf";
            if (Vki < 25m) return "Normal";
            if (Vki < 30m) return "Fazla Kilolu";
            return "Obez";
        }
    }

    public int RiskPuani
    {
        get
        {
            int puan = VkiKategorisi switch
            {
                "Zayıf" => 5,
                "Fazla Kilolu" => 10,
                "Obez" => 20,
                _ => 0
            };
            if (SigaraKullaniyor) puan += 20;
            if (KronikHastalikVar) puan += 25;
            if (DuzenliIlacKullaniyor) puan += 10;
            if (GecirilmisAmeliyatVar) puan += 10;
            if (AlerjiVar) puan += 5;
            if (AileGecmisiVar) puan += 10;
            return Math.Min(100, puan);
        }
    }

    public string RiskSeviyesi => RiskPuani <= 15 ? "Düşük" : RiskPuani <= 40 ? "Orta" : "Yüksek";
    public string VkiMetni => $"VKİ: {Vki:0.0} · {VkiKategorisi}";
    public string RiskMetni => $"Risk düzeyi: {RiskSeviyesi} ({RiskPuani}/100)";
}
