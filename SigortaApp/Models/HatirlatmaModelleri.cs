namespace SigortaApp.Models;

public class HatirlatmaSatiri
{
    public int Id { get; init; }
    public int PoliceId { get; init; }
    public string Tur { get; init; } = "";
    public string Baslik { get; init; } = "";
    public string MusteriAdSoyad { get; init; } = "";
    public string Aciklama { get; init; } = "";
    public DateTime Tarih { get; init; }
    public int KalanGun { get; init; }

    public string KalanGunMetni => KalanGun < 0
        ? $"{-KalanGun} gün gecikti"
        : KalanGun == 0 ? "Bugün" : $"{KalanGun} gün kaldı";
}
