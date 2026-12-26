using System.ComponentModel;
using SigortaApp.Data;
using SigortaApp.Services;

namespace SigortaApp.UI;

public partial class AyarlarSayfasi : UserControl, IYenilenebilirSayfa
{
    private readonly AyarService _servis = new();

    public AyarlarSayfasi()
    {
        InitializeComponent();
        Tema.FormUygula(this);
        lblDemoSurum.Text = $"Demo sürümü: {DemoVeri.Surum}";
        Tema.GridUygula(gridSayilar);
        Tema.SagaHizala(colAdet);
        colAdet.DefaultCellStyle.Font = Tema.Kalin;

        numHatirlatma.ValueChanged += (_, _) => OrnekGuncelle();
        btnHatirlatmaKaydet.Click += async (_, _) => await HatirlatmaKaydetAsync();
        btnDemoSifirla.Click += async (_, _) => await DemoVeriyiSifirlaAsync();
    }

    public async Task YenileAsync() => await YukleAsync();

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        await YukleAsync();
    }

    private async Task YukleAsync()
    {
        try
        {
            int gun = await _servis.HatirlatmaGunuAsync();
            if (IsDisposed) return;
            numHatirlatma.Value = Math.Clamp(gun, 1, 365);
            lblHatirlatmaDurum.Text = "";
            OrnekGuncelle();
            await SayilariYukleAsync();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                lblHatirlatmaDurum.ForeColor = Tema.Tehlike;
                lblHatirlatmaDurum.Text = "Ayarlar yüklenemedi: " + ex.Message;
            }
        }
    }

    private async Task SayilariYukleAsync()
    {
        var s = await _servis.VeriSayilariAsync();
        if (IsDisposed) return;

        gridSayilar.DataSource = new[]
        {
            new { Alan = "Müşteriler", Adet = s.MusteriSayisi },
            new { Alan = "Poliçeler", Adet = s.PoliceSayisi },
            new { Alan = "Hasarlar", Adet = s.HasarSayisi },
            new { Alan = "Provizyonlar", Adet = s.ProvizyonSayisi },
            new { Alan = "Zeyiller", Adet = s.ZeyilSayisi },
            new { Alan = "Ödemeler (Taksit)", Adet = s.OdemeSayisi },
            new { Alan = "Aile Bireyleri", Adet = s.AileBireyiSayisi },
            new { Alan = "Sağlık Beyanları", Adet = s.SaglikBeyaniSayisi },
            new { Alan = "Anlaşmalı Kurumlar", Adet = s.KurumSayisi },
            new { Alan = "Ürünler", Adet = s.UrunSayisi },
            new { Alan = "Teminatlar", Adet = s.TeminatSayisi },
            new { Alan = "Tarife Satırları", Adet = s.TarifeSayisi },
            new { Alan = "Vergi Tanımları", Adet = s.VergiSayisi },
            new { Alan = "Kısa Dönem Oranları", Adet = s.KisaDonemSayisi },
            new { Alan = "Kullanıcılar", Adet = s.KullaniciSayisi }
        };
        gridSayilar.ClearSelection();
    }

    private void OrnekGuncelle()
    {
        lblHatirlatmaOrnek.Text = $"Bitişe {numHatirlatma.Value:0} gün kala listelenir.";
    }

    private async Task HatirlatmaKaydetAsync()
    {
        btnHatirlatmaKaydet.Enabled = false;
        try
        {
            int gun = (int)numHatirlatma.Value;
            await _servis.HatirlatmaGunuKaydetAsync(gun);
            if (IsDisposed) return;
            lblHatirlatmaDurum.ForeColor = Tema.Basari;
            lblHatirlatmaDurum.Text = $"Hatırlatma süresi {gun} gün olarak kaydedildi.";
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                lblHatirlatmaDurum.ForeColor = Tema.Tehlike;
                lblHatirlatmaDurum.Text = "Kaydedilemedi: " + ex.Message;
            }
        }
        finally
        {
            if (!IsDisposed) btnHatirlatmaKaydet.Enabled = true;
        }
    }

    private async Task DemoVeriyiSifirlaAsync()
    {
        var cevap = MessageBox.Show(this,
            "Tüm mevcut veriler silinecek ve demo verisi yeniden yüklenecek. Bu işlem geri alınamaz.\n\nDevam edilsin mi?",
            "Demo Verisini Sıfırla", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (cevap != DialogResult.Yes) return;

        btnDemoSifirla.Enabled = false;
        btnHatirlatmaKaydet.Enabled = false;
        lblDemoDurum.ForeColor = Tema.MetinSoluk;
        lblDemoDurum.Text = "Demo verisi yükleniyor...";
        try
        {
            var sonuc = await _servis.DemoVeriyiSifirlaAsync();
            if (IsDisposed) return;
            if (!sonuc.Basarili)
            {
                lblDemoDurum.ForeColor = Tema.Tehlike;
                lblDemoDurum.Text = sonuc.Mesaj;
                return;
            }

            lblDemoDurum.ForeColor = Tema.Basari;
            lblDemoDurum.Text = sonuc.Mesaj;
            await YukleAsync();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                lblDemoDurum.ForeColor = Tema.Tehlike;
                lblDemoDurum.Text = "Demo verisi sıfırlanamadı: " + ex.Message;
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                btnDemoSifirla.Enabled = true;
                btnHatirlatmaKaydet.Enabled = true;
            }
        }
    }
}
