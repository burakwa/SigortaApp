namespace SigortaApp.Models;

public class Odeme
{
    public int Id { get; set; }
    public int PoliceId { get; set; }
    public Police Police { get; set; } = null!;
    public int TaksitNo { get; set; }
    public DateTime VadeTarihi { get; set; }
    public decimal Tutar { get; set; }
    public bool OdendiMi { get; set; }
    public DateTime? OdemeTarihi { get; set; }
}
