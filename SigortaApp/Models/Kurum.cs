namespace SigortaApp.Models;

public class Kurum
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public KurumTuru Tur { get; set; }
    public string Sehir { get; set; } = "";
    public string Telefon { get; set; } = "";
    public decimal IndirimOrani { get; set; }
    public DateTime SozlesmeBaslangic { get; set; } = DateTime.Today;
    public DateTime? SozlesmeBitis { get; set; }
    public bool Aktif { get; set; } = true;
    public string? Notlar { get; set; }
}

public class KurumSatiri
{
    public int Id { get; init; }
    public string Ad { get; init; } = "";
    public KurumTuru Tur { get; init; }
    public string TurMetni { get; init; } = "";
    public string Sehir { get; init; } = "";
    public string Telefon { get; init; } = "";
    public decimal IndirimOrani { get; init; }
    public string IndirimMetni => $"%{IndirimOrani:0.##}";
    public DateTime? SozlesmeBitis { get; init; }
    public bool Aktif { get; init; }
    public string Durum { get; init; } = "";
}
