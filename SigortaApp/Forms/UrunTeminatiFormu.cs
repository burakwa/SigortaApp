using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class UrunTeminatiFormu : Form
{
    private readonly UrunService _servis = new();
    private readonly int _urunId;
    private readonly UrunTeminati? _mevcut;

    public UrunTeminatiFormu() : this(0, null, null)
    {
    }

    public UrunTeminatiFormu(int urunId, UrunTeminati? mevcut = null, string? teminatAdi = null)
    {
        _urunId = urunId;
        _mevcut = mevcut;
        InitializeComponent();

        Text = mevcut == null ? "Teminat Ekle" : "Teminat Koşullarını Düzenle";
        lblBaslik.Text = Text;
        lblAlt.Text = mevcut == null
            ? "Ürüne yeni bir teminat ekleyin."
            : "Teminat koşullarını güncelleyin.";

        if (mevcut == null)
        {
            txtTeminat.Visible = false;
            cmbTeminat.Visible = true;
            numLimit.Value = 100000;
        }
        else
        {
            cmbTeminat.Visible = false;
            txtTeminat.Visible = true;
            txtTeminat.Text = teminatAdi ?? "";
            chkLimitsiz.Checked = mevcut.Limit == null;
            numLimit.Value = mevcut.Limit ?? 0;
            numKatilim.Value = mevcut.KatilimPayiOrani;
            numBekleme.Value = mevcut.BeklemeSuresiGun;
            txtIstisna.Text = mevcut.Istisnalar ?? "";
        }
        numLimit.Enabled = !chkLimitsiz.Checked;
        chkLimitsiz.CheckedChanged += (_, _) => numLimit.Enabled = !chkLimitsiz.Checked;

        btnKaydet.Click += Kaydet_Click;
        btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;

        Tema.FormUygula(this);
        chkLimitsiz.ForeColor = Tema.Metin;
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (_mevcut != null) return;

        var secenekler = await _servis.EklenebilirTeminatlarAsync(_urunId);
        cmbTeminat.DataSource = secenekler;
        cmbTeminat.SelectedIndex = -1;

        if (secenekler.Count == 0)
        {
            lblHata.Text = "Eklenebilecek teminat kalmadı. Önce Teminatlar ekranından yeni teminat tanımlayın.";
            btnKaydet.Enabled = false;
        }
    }

    private async void Kaydet_Click(object? sender, EventArgs e)
    {
        lblHata.Text = "";

        int teminatId;
        if (_mevcut != null)
        {
            teminatId = _mevcut.TeminatId;
        }
        else if (cmbTeminat.SelectedItem is Teminat secili)
        {
            teminatId = secili.Id;
        }
        else
        {
            lblHata.Text = "Listeden bir teminat seçin.";
            return;
        }

        btnKaydet.Enabled = false;

        var ut = new UrunTeminati
        {
            Id = _mevcut?.Id ?? 0,
            UrunId = _urunId,
            TeminatId = teminatId,
            Limit = chkLimitsiz.Checked ? null : numLimit.Value,
            KatilimPayiOrani = numKatilim.Value,
            BeklemeSuresiGun = (int)numBekleme.Value,
            Istisnalar = string.IsNullOrWhiteSpace(txtIstisna.Text) ? null : txtIstisna.Text.Trim()
        };

        var sonuc = await _servis.TeminatKaydetAsync(ut);

        if (sonuc.Basarili)
        {
            DialogResult = DialogResult.OK;
        }
        else
        {
            lblHata.Text = sonuc.Mesaj;
            btnKaydet.Enabled = true;
        }
    }
}
