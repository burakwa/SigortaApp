using System.Drawing;
using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class ZeyilFormu : Form
{
    private readonly PoliceService _policeServis = new();
    private readonly ZeyilService _zeyilServis = new();
    private readonly int _policeId;
    private readonly Color _baslikRengi;
    private bool _hazir;
    private bool _uygun;
    private bool _kaydediliyor;
    private int _secenekSurum;

    public ZeyilFormu() : this(0) { }

    public ZeyilFormu(int policeId)
    {
        _policeId = policeId;
        InitializeComponent();
        Tema.FormUygula(this);
        _baslikRengi = lblSecim.ForeColor;

        cmbTur.SelectedIndex = 0;
        cmbTur.SelectedIndexChanged += async (_, _) => await YukleSecenekleriAsync();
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
        await YukleAsync();
    }

    private ZeyilTuru SeciliTur => (ZeyilTuru)Math.Max(0, cmbTur.SelectedIndex);

    private async Task YukleAsync()
    {
        var detay = await _policeServis.DetayGetirAsync(_policeId);
        if (detay == null)
        {
            MessageBox.Show(this, "Poliçe bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.Cancel;
            return;
        }

        var p = detay.Police;
        lblPoliceOzet.Text =
            $"{p.PoliceNo}  ·  {detay.Musteri.AdSoyad}  ·  {detay.UrunAdi}\n" +
            $"Dönem: {p.BaslangicTarihi:dd.MM.yyyy} – {p.BitisTarihi:dd.MM.yyyy}   ·   Prim: {p.Prim:N2} ₺";

        bool gecerliDonem = p.BitisTarihi.Date >= p.BaslangicTarihi.Date;
        _uygun = p.Durum == PoliceDurumu.Bagli && gecerliDonem;

        if (!_uygun)
        {
            lblHata.Text = p.Durum switch
            {
                PoliceDurumu.Teklif => "Teklif durumundaki kayda zeyil eklenemez. Önce poliçeleştirin.",
                PoliceDurumu.Iptal => "İptal edilmiş poliçeye zeyil eklenemez.",
                PoliceDurumu.Yenilendi => "Yenilenmiş poliçeye zeyil eklenemez.",
                _ => "Poliçe dönemi geçersiz."
            };
            cmbTur.Enabled = false;
            dtYururluk.Enabled = false;
            numPrimFarki.Enabled = false;
            txtAciklama.Enabled = false;
            lblSecim.Visible = false;
            cmbSecim.Visible = false;
            btnKaydet.Enabled = false;
            return;
        }

        dtYururluk.MinDate = p.BaslangicTarihi.Date;
        dtYururluk.MaxDate = p.BitisTarihi.Date;
        var varsayilan = DateTime.Today;
        if (varsayilan < p.BaslangicTarihi.Date) varsayilan = p.BaslangicTarihi.Date;
        if (varsayilan > p.BitisTarihi.Date) varsayilan = p.BitisTarihi.Date;
        dtYururluk.Value = varsayilan;

        _hazir = true;
        await YukleSecenekleriAsync();
    }

    private async Task YukleSecenekleriAsync()
    {
        if (!_hazir || IsDisposed) return;

        int surum = ++_secenekSurum;
        var tur = SeciliTur;
        lblHata.Text = "";

        bool teminatTuru = tur == ZeyilTuru.TeminatEkleme || tur == ZeyilTuru.TeminatCikarma;
        lblSecim.Visible = teminatTuru;
        cmbSecim.Visible = teminatTuru;
        lblSecim.ForeColor = _baslikRengi;

        if (!teminatTuru)
        {
            cmbSecim.DataSource = null;
            return;
        }

        bool ekleme = tur == ZeyilTuru.TeminatEkleme;
        lblSecim.Text = ekleme ? "Eklenecek Teminat" : "Çıkarılacak Teminat";
        cmbSecim.Enabled = false;
        cmbSecim.DataSource = null;

        try
        {
            var liste = await _zeyilServis.TeminatSecenekleriAsync(_policeId, ekleme);
            if (surum != _secenekSurum || IsDisposed) return;

            if (liste.Count == 0)
            {
                lblSecim.Text = (ekleme ? "Eklenecek Teminat" : "Çıkarılacak Teminat") + " (uygun kayıt yok)";
                lblSecim.ForeColor = Tema.Tehlike;
                return;
            }

            cmbSecim.DisplayMember = "Gorunum";
            cmbSecim.ValueMember = "Id";
            cmbSecim.DataSource = liste;
            cmbSecim.SelectedIndex = 0;
            cmbSecim.Enabled = true;
        }
        catch (Exception ex)
        {
            if (surum != _secenekSurum || IsDisposed) return;
            lblHata.Text = "Teminatlar yüklenemedi: " + ex.Message;
        }
    }

    private async Task KaydetAsync()
    {
        if (!_uygun || !_hazir || _kaydediliyor) return;

        lblHata.Text = "";
        var tur = SeciliTur;
        string aciklama = txtAciklama.Text.Trim();
        if (aciklama.Length == 0)
        {
            lblHata.Text = "Açıklama boş olamaz.";
            txtAciklama.Focus();
            return;
        }

        int? urunTeminatiId = null;
        int? policeTeminatiId = null;
        if (tur == ZeyilTuru.TeminatEkleme || tur == ZeyilTuru.TeminatCikarma)
        {
            if (cmbSecim.SelectedValue is not int secimId || secimId <= 0)
            {
                lblHata.Text = "Lütfen bir teminat seçin.";
                cmbSecim.Focus();
                return;
            }
            if (tur == ZeyilTuru.TeminatEkleme) urunTeminatiId = secimId;
            else policeTeminatiId = secimId;
        }

        var zeyil = new Zeyil
        {
            PoliceId = _policeId,
            Tur = tur,
            YururlukTarihi = dtYururluk.Value.Date,
            Aciklama = aciklama,
            PrimFarki = numPrimFarki.Value
        };

        _kaydediliyor = true;
        btnKaydet.Enabled = false;
        btnIptal.Enabled = false;
        try
        {
            var sonuc = await _zeyilServis.EkleAsync(zeyil, urunTeminatiId, policeTeminatiId);
            if (!sonuc.Basarili)
            {
                lblHata.Text = sonuc.Mesaj;
                return;
            }

            MessageBox.Show(this, sonuc.Mesaj, "Zeyil Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                btnKaydet.Enabled = _uygun && lblHata.Text.Length == 0;
                btnIptal.Enabled = true;
            }
        }
    }
}
