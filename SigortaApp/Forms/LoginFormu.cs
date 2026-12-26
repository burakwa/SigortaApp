using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class LoginFormu : Form
{
    private readonly KullaniciService _servis = new();
    private bool _girisYapiliyor;

    public Kullanici? GirisYapan { get; private set; }

    public LoginFormu()
    {
        InitializeComponent();
        AcceptButton = btnGiris;
        CancelButton = btnKapat;

        btnGiris.Click += async (_, _) => await GirisYapAsync();
        btnKapat.Click += (_, _) => DialogResult = DialogResult.Cancel;
        txtKullaniciAdi.Kutu.TextChanged += (_, _) => lblHata.Text = "";
        txtParola.Kutu.TextChanged += (_, _) => lblHata.Text = "";
        Shown += (_, _) => txtKullaniciAdi.Kutu.Focus();

        Tema.FormUygula(this);
    }

    private async Task GirisYapAsync()
    {
        if (_girisYapiliyor) return;
        lblHata.Text = "";

        if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Kutu.Text))
        {
            lblHata.Text = "Kullanıcı adınızı girin.";
            txtKullaniciAdi.Kutu.Focus();
            return;
        }
        if (string.IsNullOrEmpty(txtParola.Kutu.Text))
        {
            lblHata.Text = "Parolanızı girin.";
            txtParola.Kutu.Focus();
            return;
        }

        _girisYapiliyor = true;
        btnGiris.Enabled = false;
        try
        {
            var sonuc = await _servis.GirisAsync(txtKullaniciAdi.Kutu.Text, txtParola.Kutu.Text);
            if (IsDisposed) return;

            if (!sonuc.Basarili || sonuc.Veri == null)
            {
                lblHata.Text = sonuc.Mesaj;
                txtParola.Kutu.SelectAll();
                txtParola.Kutu.Focus();
                return;
            }

            GirisYapan = sonuc.Veri;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            if (!IsDisposed) lblHata.Text = "Giriş sırasında hata oluştu: " + ex.Message;
        }
        finally
        {
            _girisYapiliyor = false;
            if (!IsDisposed) btnGiris.Enabled = true;
        }
    }
}
