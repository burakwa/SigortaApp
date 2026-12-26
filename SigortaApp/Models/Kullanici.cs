namespace SigortaApp.Models;

public class Kullanici
{
    public int Id { get; set; }
    public string KullaniciAdi { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public string ParolaHash { get; set; } = "";
    public string ParolaSalt { get; set; } = "";
    public KullaniciRolu Rol { get; set; } = KullaniciRolu.Personel;
    public bool Aktif { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime? SonGirisTarihi { get; set; }

    public string RolMetni => Rol == KullaniciRolu.Admin ? "Yönetici" : "Personel";
    public string DurumMetni => Aktif ? "Aktif" : "Pasif";
    public string SonGirisMetni => SonGirisTarihi.HasValue
        ? SonGirisTarihi.Value.ToString("dd.MM.yyyy HH:mm")
        : "Hiç giriş yapmadı";
}
