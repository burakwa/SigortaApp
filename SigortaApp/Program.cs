using Microsoft.EntityFrameworkCore;
using SigortaApp.Data;
using SigortaApp.Forms;
using SigortaApp.Services;

namespace SigortaApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            // Bekleyen migration'ları uygular; veritabanı yoksa oluşturur
            using var db = new AppDbContext();
            db.Database.Migrate();

            // İlk açılışta veya yeni demo sürümünde düzenli örnek verileri yükler
            DemoVeri.GerekirseYukleAsync().GetAwaiter().GetResult();

            // Hiç kullanıcı yoksa varsayılan yönetici hesabını oluşturur (admin / admin123)
            KullaniciService.VarsayilanOlusturAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString(), "Veritabanı hatası");
            return;
        }

        while (true)
        {
            using var login = new LoginFormu();
            if (login.ShowDialog() != DialogResult.OK || login.GirisYapan == null) break;

            using var ana = new AnaForm(login.GirisYapan);
            Application.Run(ana);
            if (!ana.CikisIstendi) break;
        }
    }
}
