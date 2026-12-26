using System.ComponentModel;
using SigortaApp.Models;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class AnaForm : Form
{
    private readonly Kullanici? _kullanici;
    private readonly Dictionary<MenuButonu, Func<UserControl>> _sayfalar = new();
    private readonly Dictionary<MenuButonu, UserControl> _olusturulanlar = new();
    private MenuButonu? _aktif;

    public bool CikisIstendi { get; private set; }

    public AnaForm() : this(null)
    {
    }

    public AnaForm(Kullanici? kullanici)
    {
        _kullanici = kullanici;
        InitializeComponent();

        _sayfalar[btnAnaSayfa] = () => new AnaSayfa();
        _sayfalar[btnMusteriler] = () => new MusteriListeSayfasi();
        _sayfalar[btnPoliceler] = () => new PoliceListeSayfasi();
        _sayfalar[btnHasarlar] = () => new HasarListeSayfasi();
        _sayfalar[btnProvizyonlar] = () => new ProvizyonListeSayfasi();
        _sayfalar[btnHatirlatmalar] = () => new HatirlatmalarSayfasi();
        _sayfalar[btnRaporlar] = () => new RaporlarSayfasi();
        _sayfalar[btnUrunler] = () => new UrunListeSayfasi();
        _sayfalar[btnTeminatlar] = () => new TeminatListeSayfasi();
        _sayfalar[btnTarifeler] = () => new TanimlarSayfasi();
        _sayfalar[btnKurumlar] = () => new KurumListeSayfasi();
        _sayfalar[btnKullanicilar] = () => new KullanicilarSayfasi(kullanici?.Id ?? 0);
        _sayfalar[btnAyarlar] = () => new AyarlarSayfasi();

        if (kullanici == null || kullanici.Rol != KullaniciRolu.Admin)
            btnKullanicilar.Visible = false;

        foreach (var btn in _sayfalar.Keys)
        {
            var dugme = btn;
            dugme.Click += async (_, _) => await GitAsync(dugme);
        }

        btnParola.Click += async (_, _) => await ParolaDegistirAsync();
        btnCikis.Click += (_, _) => CikisYap();
        Load += async (_, _) =>
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            await GitAsync(btnAnaSayfa);
        };

        if (kullanici != null)
        {
            lblKullaniciAd.Text = kullanici.AdSoyad;
            lblKullaniciRol.Text = kullanici.RolMetni;
        }
        else
        {
            lblKullaniciAd.Text = "Demo Kullanıcı";
            lblKullaniciRol.Text = "Giriş yapılmadı";
            btnParola.Enabled = false;
        }
    }

    private async Task ParolaDegistirAsync()
    {
        if (_kullanici == null) return;
        using var form = new ParolaDegistirFormu(_kullanici.Id);
        if (form.ShowDialog(this) == DialogResult.OK)
            MessageBox.Show(this, "Parolanız güncellendi.", "SigortaApp",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void CikisYap()
    {
        var cevap = MessageBox.Show(this,
            "Oturumunuz kapatılacak ve giriş ekranına döneceksiniz. Devam edilsin mi?",
            "Çıkış Yap", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes) return;

        CikisIstendi = true;
        Close();
    }

    private async Task GitAsync(MenuButonu hedef)
    {
        if (_aktif == hedef) return;
        if (!_sayfalar.TryGetValue(hedef, out var olustur)) return;

        _aktif = hedef;
        foreach (var b in _sayfalar.Keys)
            b.Aktif = b == hedef;

        foreach (var s in _olusturulanlar.Values)
            s.Visible = false;

        var yeni = false;
        if (!_olusturulanlar.TryGetValue(hedef, out var sayfa))
        {
            sayfa = olustur();
            sayfa.Dock = DockStyle.Fill;
            _olusturulanlar[hedef] = sayfa;
            pnlIcerik.Controls.Add(sayfa);
            yeni = true;
        }

        sayfa.Visible = true;
        sayfa.BringToFront();

        if (!yeni && sayfa is IYenilenebilirSayfa yenilenebilir)
        {
            try
            {
                await yenilenebilir.YenileAsync();
            }
            catch (Exception ex)
            {
                if (!IsDisposed && sayfa.Visible)
                    MessageBox.Show(this, "Sayfa yenilenemedi: " + ex.Message, "SigortaApp",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
