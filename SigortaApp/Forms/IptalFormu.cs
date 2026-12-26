using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class IptalFormu : Form
{
    private readonly PoliceService _servis = new();
    private readonly int _policeId;
    private bool _hazir;
    private bool _kaydediliyor;
    private bool _hesapBasarili;
    private int _hesapSurum;

    public IptalFormu() : this(0) { }

    public IptalFormu(int policeId)
    {
        _policeId = policeId;
        InitializeComponent();
        Tema.FormUygula(this);
        cmbYontem.SelectedIndex = 0;
        dtIptal.ValueChanged += async (_, _) => await HesaplaAsync();
        cmbYontem.SelectedIndexChanged += async (_, _) => await HesaplaAsync();
        btnOnayla.Click += async (_, _) => await OnaylaAsync();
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

    private async Task YukleAsync()
    {
        var detay = await _servis.DetayGetirAsync(_policeId);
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

        if (p.BitisTarihi.Date < p.BaslangicTarihi.Date)
        {
            lblHata.Text = "Poliçe dönemi geçersiz.";
            return;
        }

        dtIptal.MinDate = p.BaslangicTarihi.Date;
        dtIptal.MaxDate = p.BitisTarihi.Date;

        var varsayilan = DateTime.Today;
        if (varsayilan < p.BaslangicTarihi.Date) varsayilan = p.BaslangicTarihi.Date;
        if (varsayilan > p.BitisTarihi.Date) varsayilan = p.BitisTarihi.Date;
        dtIptal.Value = varsayilan;

        _hazir = true;
        await HesaplaAsync();
    }

    private IptalYontemi SeciliYontem =>
        cmbYontem.SelectedIndex == 1 ? IptalYontemi.KisaDonemTarifesi : IptalYontemi.GunEsasli;

    private async Task HesaplaAsync()
    {
        if (!_hazir || _kaydediliyor || IsDisposed) return;

        int surum = ++_hesapSurum;
        _hesapBasarili = false;
        btnOnayla.Enabled = false;
        lblHata.Text = "";
        lblHesapAciklama.Text = "Hesaplanıyor...";

        try
        {
            var sonuc = await _servis.IptalHesaplaAsync(_policeId, dtIptal.Value.Date, SeciliYontem);
            if (surum != _hesapSurum || IsDisposed) return;

            if (!sonuc.Basarili || sonuc.Veri == null)
            {
                _hesapBasarili = false;
                btnOnayla.Enabled = false;
                lblHata.Text = sonuc.Mesaj;
                lblHesapAciklama.Text = "";
                lblBrutDeger.Text = "—";
                lblKazanilanDeger.Text = "—";
                lblIadeDeger.Text = "—";
                return;
            }

            var hesap = sonuc.Veri;
            lblHesapAciklama.Text = hesap.Aciklama;
            lblBrutDeger.Text = $"{hesap.BrutPrim:N2} ₺";
            lblKazanilanDeger.Text = $"{hesap.KazanilanPrim:N2} ₺";
            lblIadeDeger.Text = $"{hesap.IadeTutari:N2} ₺";
            _hesapBasarili = true;
            btnOnayla.Enabled = true;
        }
        catch (Exception ex)
        {
            if (surum != _hesapSurum || IsDisposed) return;
            _hesapBasarili = false;
            btnOnayla.Enabled = false;
            lblHata.Text = "Hesaplama sırasında hata oluştu: " + ex.Message;
        }
    }

    private async Task OnaylaAsync()
    {
        if (!_hesapBasarili || _kaydediliyor) return;

        var cevap = MessageBox.Show(this,
            $"Poliçe {dtIptal.Value:dd.MM.yyyy} tarihinde iptal edilecek. Bu işlem geri alınamaz. Devam edilsin mi?",
            "İptal Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (cevap != DialogResult.Yes) return;

        _kaydediliyor = true;
        btnOnayla.Enabled = false;
        btnIptal.Enabled = false;
        try
        {
            var sonuc = await _servis.IptalEtAsync(_policeId, dtIptal.Value.Date, SeciliYontem, txtNeden.Text);
            if (!sonuc.Basarili)
            {
                lblHata.Text = sonuc.Mesaj;
                return;
            }

            MessageBox.Show(this, sonuc.Mesaj, "Poliçe İptal Edildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                btnOnayla.Enabled = _hesapBasarili && lblHata.Text.Length == 0;
                btnIptal.Enabled = true;
            }
        }
    }
}
