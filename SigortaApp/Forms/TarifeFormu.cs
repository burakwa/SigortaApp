using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class TarifeFormu : Form
{
    private readonly TarifeService _servis = new();
    private readonly UrunService _urunServis = new();
    private readonly TarifeSatiri? _mevcut;
    private bool _kaydediliyor;

    public TarifeFormu()
    {
        _mevcut = null;
        InitializeComponent();
        Kurulum();
    }

    public TarifeFormu(TarifeSatiri mevcut)
    {
        _mevcut = mevcut;
        InitializeComponent();
        Kurulum();
    }

    private void Kurulum()
    {
        Tema.FormUygula(this);
        cmbGrup.SelectedIndex = 0;

        if (_mevcut != null)
        {
            lblBaslik.Text = "Tarife Satırını Düzenle";
            Text = "Tarife Satırı Düzenle";
            GrupSec(_mevcut.Grup);
            numYasMin.Value = Math.Clamp(_mevcut.YasMin, 0, 120);
            numYasMax.Value = Math.Clamp(_mevcut.YasMax, 0, 120);
            numYillikPrim.Value = Math.Clamp(_mevcut.YillikPrim, numYillikPrim.Minimum, numYillikPrim.Maximum);
            dtBaslangic.Value = _mevcut.GecerliBaslangic.Date;
            chkSuresiz.Checked = _mevcut.GecerliBitis == null;
            dtBitis.Value = _mevcut.GecerliBitis?.Date ?? DateTime.Today.AddYears(1);
        }
        else
        {
            dtBaslangic.Value = DateTime.Today;
            dtBitis.Value = DateTime.Today.AddYears(1);
        }

        dtBitis.Enabled = !chkSuresiz.Checked;
        chkSuresiz.CheckedChanged += (_, _) => dtBitis.Enabled = !chkSuresiz.Checked;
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

            if (urunler.Count == 0)
            {
                lblHata.Text = "Önce en az bir ürün tanımlamalısın.";
                btnKaydet.Enabled = false;
                return;
            }

            var secenekler = urunler
                .Select(u => new Secenek { Id = u.Id, Gorunum = $"{u.Kod} · {u.Ad}" })
                .ToList();

            cmbUrun.DisplayMember = "Gorunum";
            cmbUrun.ValueMember = "Id";
            cmbUrun.DataSource = secenekler;

            if (_mevcut != null)
            {
                cmbUrun.SelectedValue = _mevcut.UrunId;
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

    private TarifeGrubu SeciliGrup => cmbGrup.SelectedIndex switch
    {
        1 => TarifeGrubu.Aile,
        2 => TarifeGrubu.Kurumsal,
        _ => TarifeGrubu.Bireysel
    };

    private void GrupSec(TarifeGrubu grup)
    {
        cmbGrup.SelectedIndex = grup switch
        {
            TarifeGrubu.Aile => 1,
            TarifeGrubu.Kurumsal => 2,
            _ => 0
        };
    }

    private async Task KaydetAsync()
    {
        if (_kaydediliyor) return;
        lblHata.Text = "";

        if (cmbUrun.SelectedValue is not int urunId || urunId <= 0)
        {
            lblHata.Text = "Lütfen bir ürün seçin.";
            cmbUrun.Focus();
            return;
        }

        int yasMin = (int)numYasMin.Value;
        int yasMax = (int)numYasMax.Value;
        if (yasMax < yasMin)
        {
            lblHata.Text = "Maksimum yaş, minimum yaştan küçük olamaz.";
            numYasMax.Focus();
            return;
        }

        decimal prim = numYillikPrim.Value;
        if (prim <= 0)
        {
            lblHata.Text = "Yıllık prim 0'dan büyük olmalı.";
            numYillikPrim.Focus();
            return;
        }

        var baslangic = dtBaslangic.Value.Date;
        DateTime? bitis = chkSuresiz.Checked ? null : dtBitis.Value.Date;
        if (bitis.HasValue && bitis.Value < baslangic)
        {
            lblHata.Text = "Geçerlilik bitiş tarihi başlangıçtan önce olamaz.";
            dtBitis.Focus();
            return;
        }

        var tarife = new TarifeSatiri
        {
            Id = _mevcut?.Id ?? 0,
            UrunId = urunId,
            Grup = SeciliGrup,
            YasMin = yasMin,
            YasMax = yasMax,
            YillikPrim = prim,
            GecerliBaslangic = baslangic,
            GecerliBitis = bitis
        };

        _kaydediliyor = true;
        btnKaydet.Enabled = false;
        btnIptal.Enabled = false;
        try
        {
            var sonuc = await _servis.TarifeKaydetAsync(tarife);
            if (!sonuc.Basarili)
            {
                lblHata.Text = sonuc.Mesaj;
                return;
            }

            MessageBox.Show(this, sonuc.Mesaj, "Tarife", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
