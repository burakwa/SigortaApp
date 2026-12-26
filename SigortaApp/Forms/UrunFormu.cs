using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class UrunFormu : Form
{
    private readonly UrunService _servis = new();
    private readonly Urun? _mevcut;

    public UrunFormu() : this(null)
    {
    }

    public UrunFormu(Urun? mevcut = null)
    {
        _mevcut = mevcut;
        InitializeComponent();

        Text = mevcut == null ? "Yeni Ürün" : "Ürünü Düzenle";
        lblBaslik.Text = Text;
        lblAlt.Text = mevcut == null
            ? "Yeni bir sigorta ürünü tanımlayın."
            : "Ürün bilgilerini güncelleyin.";

        // Sıra UrunTuru enum sırasıyla aynıdır (0, 1, 2, 3)
        cmbTur.Items.AddRange(Enum.GetValues<UrunTuru>()
            .Select(t => (object)UrunService.TurMetni(t)).ToArray());
        cmbTur.SelectedIndex = 0;

        if (mevcut != null)
        {
            txtKod.Text = mevcut.Kod;
            txtAd.Text = mevcut.Ad;
            cmbTur.SelectedIndex = (int)mevcut.Tur;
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

        var u = new Urun
        {
            Id = _mevcut?.Id ?? 0,
            Kod = txtKod.Text,
            Ad = txtAd.Text,
            Tur = (UrunTuru)cmbTur.SelectedIndex,
            Aciklama = string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text,
            Aktif = _mevcut?.Aktif ?? true
        };

        var sonuc = _mevcut == null
            ? await _servis.EkleAsync(u)
            : await _servis.GuncelleAsync(u);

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
