using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class KisaDonemFormu : Form
{
    private readonly TarifeService _servis = new();
    private readonly KisaDonemOrani? _mevcut;
    private bool _kaydediliyor;

    public KisaDonemFormu()
    {
        _mevcut = null;
        InitializeComponent();
        Kurulum();
    }

    public KisaDonemFormu(KisaDonemOrani mevcut)
    {
        _mevcut = mevcut;
        InitializeComponent();
        Kurulum();
    }

    private void Kurulum()
    {
        Tema.FormUygula(this);

        if (_mevcut != null)
        {
            lblBaslik.Text = "Kısa Dönem Oranını Düzenle";
            Text = "Kısa Dönem Oranı Düzenle";
            numGun.Value = Math.Clamp(_mevcut.MaxGun, (int)numGun.Minimum, (int)numGun.Maximum);
            numOran.Value = Math.Clamp(_mevcut.PrimOrani, numOran.Minimum, numOran.Maximum);
        }

        btnKaydet.Click += async (_, _) => await KaydetAsync();
        btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel;
        };
    }

    private async Task KaydetAsync()
    {
        if (_kaydediliyor) return;
        lblHata.Text = "";

        var oran = new KisaDonemOrani
        {
            Id = _mevcut?.Id ?? 0,
            MaxGun = (int)numGun.Value,
            PrimOrani = numOran.Value
        };

        _kaydediliyor = true;
        btnKaydet.Enabled = false;
        btnIptal.Enabled = false;
        try
        {
            var sonuc = await _servis.KisaDonemKaydetAsync(oran);
            if (!sonuc.Basarili)
            {
                lblHata.Text = sonuc.Mesaj;
                return;
            }

            MessageBox.Show(this, sonuc.Mesaj, "Kısa Dönem Oranı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            lblHata.Text = "İşlem sırasında hata oluştu: " + ex.Message;
        }
        finally
        {
            _kaydediliyor = false;
            if (!IsDisposed)
            {
                btnKaydet.Enabled = true;
                btnIptal.Enabled = true;
            }
        }
    }
}
