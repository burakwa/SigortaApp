using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class VergiFormu : Form
{
    private readonly TarifeService _servis = new();
    private readonly UrunService _urunServis = new();
    private readonly VergiParametresi? _mevcut;
    private bool _kaydediliyor;

    public VergiFormu()
    {
        _mevcut = null;
        InitializeComponent();
        Kurulum();
    }

    public VergiFormu(VergiParametresi mevcut)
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
            lblBaslik.Text = "Vergi Tanımını Düzenle";
            Text = "Vergi Tanımı Düzenle";
            txtAd.Text = _mevcut.Ad;
            numOran.Value = Math.Clamp(_mevcut.Oran, numOran.Minimum, numOran.Maximum);
            chkAktif.Checked = _mevcut.Aktif;
            dtBaslangic.Value = _mevcut.GecerliBaslangic.Date;
        }
        else
        {
            numOran.Value = 5m;
            dtBaslangic.Value = DateTime.Today;
        }

        btnKaydet.Click += async (_, _) => await KaydetAsync();
        btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel;
        };
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        try
        {
            var urunler = await _urunServis.ListeleAsync();
            if (IsDisposed) return;

            var secenekler = new List<Secenek> { new() { Id = 0, Gorunum = "Tüm ürünler" } };
            secenekler.AddRange(urunler.Select(u => new Secenek
            {
                Id = u.Id,
                Gorunum = $"{u.Kod} · {u.Ad}"
            }));

            cmbUrun.DisplayMember = "Gorunum";
            cmbUrun.ValueMember = "Id";
            cmbUrun.DataSource = secenekler;

            if (_mevcut != null)
            {
                cmbUrun.SelectedValue = _mevcut.UrunId ?? 0;
                if (cmbUrun.SelectedIndex < 0) cmbUrun.SelectedIndex = 0;
            }
            else
            {
                cmbUrun.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed) lblHata.Text = "Ürünler yüklenemedi: " + ex.Message;
        }
    }

    private async Task KaydetAsync()
    {
        if (_kaydediliyor) return;
        lblHata.Text = "";

        string ad = txtAd.Text.Trim();
        if (ad.Length == 0)
        {
            lblHata.Text = "Vergi adı boş olamaz.";
            txtAd.Focus();
            return;
        }

        int urunId = cmbUrun.SelectedValue is int id ? id : 0;
        var vergi = new VergiParametresi
        {
            Id = _mevcut?.Id ?? 0,
            Ad = ad,
            Oran = numOran.Value,
            UrunId = urunId == 0 ? null : urunId,
            Aktif = chkAktif.Checked,
            GecerliBaslangic = dtBaslangic.Value.Date
        };

        _kaydediliyor = true;
        btnKaydet.Enabled = false;
        btnIptal.Enabled = false;
        try
        {
            var sonuc = await _servis.VergiKaydetAsync(vergi);
            if (!sonuc.Basarili)
            {
                lblHata.Text = sonuc.Mesaj;
                return;
            }

            MessageBox.Show(this, sonuc.Mesaj, "Vergi Tanımı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
