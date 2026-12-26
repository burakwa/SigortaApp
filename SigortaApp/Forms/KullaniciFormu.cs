using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class KullaniciFormu : Form
{
    private readonly KullaniciService _servis = new();
    private readonly Kullanici? _mevcut;
    private readonly int _islemYapanId;

    public KullaniciFormu() : this(null, 0)
    {
    }

    public KullaniciFormu(Kullanici? mevcut = null, int islemYapanId = 0)
    {
        _mevcut = mevcut;
        _islemYapanId = islemYapanId;
        InitializeComponent();

        bool yeni = mevcut == null;
        Text = yeni ? "Yeni Kullanıcı" : "Kullanıcıyı Düzenle";
        lblBaslik.Text = Text;
        lblAlt.Text = yeni
            ? "Panele giriş yapacak yeni bir kullanıcı oluşturun."
            : "Kullanıcının bilgilerini, rolünü ve parolasını güncelleyin.";

        cmbRol.Items.AddRange(new object[] { "Personel", "Yönetici" });

        if (mevcut != null)
        {
            txtKullaniciAdi.Text = mevcut.KullaniciAdi;
            txtKullaniciAdi.Enabled = false;
            txtKullaniciAdi.BackColor = Color.FromArgb(243, 244, 246);
            txtAdSoyad.Text = mevcut.AdSoyad;
            cmbRol.SelectedIndex = mevcut.Rol == KullaniciRolu.Admin ? 1 : 0;
            chkAktif.Checked = mevcut.Aktif;
            lblParolaEtiket.Text = "Yeni Parola (boş bırakılırsa değişmez)";
            lblParolaTekrarEtiket.Text = "Yeni Parola Tekrar";
        }
        else
        {
            cmbRol.SelectedIndex = 0;
            chkAktif.Checked = true;
        }

        btnKaydet.Click += Kaydet_Click;
        btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;

        Tema.FormUygula(this);
        chkAktif.ForeColor = Tema.Metin;
    }

    private async void Kaydet_Click(object? sender, EventArgs e)
    {
        lblHata.Text = "";

        string parola = txtParola.Text;
        string tekrar = txtParolaTekrar.Text;
        if (parola != tekrar)
        {
            lblHata.Text = "Parolalar eşleşmiyor.";
            return;
        }

        btnKaydet.Enabled = false;
        var rol = cmbRol.SelectedIndex == 1 ? KullaniciRolu.Admin : KullaniciRolu.Personel;

        Sonuc sonuc;
        if (_mevcut == null)
        {
            var k = new Kullanici
            {
                KullaniciAdi = txtKullaniciAdi.Text,
                AdSoyad = txtAdSoyad.Text,
                Rol = rol,
                Aktif = chkAktif.Checked
            };
            sonuc = await _servis.EkleAsync(k, parola);
        }
        else
        {
            var k = new Kullanici
            {
                Id = _mevcut.Id,
                KullaniciAdi = _mevcut.KullaniciAdi,
                AdSoyad = txtAdSoyad.Text,
                Rol = rol,
                Aktif = chkAktif.Checked
            };
            sonuc = await _servis.GuncelleAsync(k, string.IsNullOrEmpty(parola) ? null : parola, _islemYapanId);
        }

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
