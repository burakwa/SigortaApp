using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class TeminatFormu : Form
{
    private readonly TeminatService _servis = new();
    private readonly Teminat? _mevcut;

    public TeminatFormu() : this(null)
    {
    }

    public TeminatFormu(Teminat? mevcut = null)
    {
        _mevcut = mevcut;
        InitializeComponent();

        Text = mevcut == null ? "Yeni Teminat" : "Teminatı Düzenle";
        lblBaslik.Text = Text;
        lblAlt.Text = mevcut == null
            ? "Yeni bir teminat tanımı oluşturun."
            : "Teminat tanımını güncelleyin.";

        if (mevcut != null)
        {
            txtKod.Text = mevcut.Kod;
            txtAd.Text = mevcut.Ad;
            txtAciklama.Text = mevcut.Aciklama ?? "";
        }

        btnKaydet.Click += Kaydet_Click;
        btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;

        Tema.FormUygula(this);
    }

    private async void Kaydet_Click(object? sender, EventArgs e)
    {
        lblHata.Text = "";
        btnKaydet.Enabled = false;

        var t = new Teminat
        {
            Id = _mevcut?.Id ?? 0,
            Kod = txtKod.Text,
            Ad = txtAd.Text,
            Aciklama = string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text
        };

        var sonuc = _mevcut == null
            ? await _servis.EkleAsync(t)
            : await _servis.GuncelleAsync(t);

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
