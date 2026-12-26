using SigortaApp.Helpers;
using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class MusteriFormu : Form
{
    private readonly MusteriService _servis = new();
    private readonly Musteri? _mevcut;

    public MusteriFormu() : this(null)
    {
    }

    public MusteriFormu(Musteri? mevcut)
    {
        _mevcut = mevcut;
        InitializeComponent();

        Text = mevcut == null ? "Yeni Müşteri" : "Müşteriyi Düzenle";
        lblBaslik.Text = Text;
        lblAlt.Text = mevcut == null
            ? "Zorunlu alanları doldurarak yeni müşteri oluşturun."
            : "Müşteri bilgilerini güncelleyin.";

        dtDogum.MaxDate = DateTime.Today;

        if (mevcut != null)
        {
            txtTc.Text = mevcut.TcKimlikNo;
            txtAd.Text = mevcut.Ad;
            txtSoyad.Text = mevcut.Soyad;
            dtDogum.Value = mevcut.DogumTarihi;
            txtTelefon.Text = mevcut.Telefon;
            txtEmail.Text = mevcut.Email ?? "";
            txtAdres.Text = mevcut.Adres ?? "";
        }

        txtTc.KeyPress += (_, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        };
        txtTc.TextChanged += (_, _) => TcKontrol();
        TcKontrol();

        btnKaydet.Click += Kaydet_Click;
        btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;

        Tema.FormUygula(this);
    }

    private void TcKontrol()
    {
        var t = txtTc.Text;
        if (t.Length == 0)
        {
            lblTc.Text = "";
            return;
        }

        if (t.Length < 11)
        {
            lblTc.ForeColor = Tema.MetinSoluk;
            lblTc.Text = $"{t.Length}/11";
        }
        else if (TcKimlikDogrulayici.Gecerlimi(t))
        {
            lblTc.ForeColor = Tema.Basari;
            lblTc.Text = "Geçerli T.C. Kimlik No";
        }
        else
        {
            lblTc.ForeColor = Tema.Tehlike;
            lblTc.Text = "Geçersiz T.C. Kimlik No";
        }
    }

    private async void Kaydet_Click(object? sender, EventArgs e)
    {
        lblHata.Text = "";
        btnKaydet.Enabled = false;

        var m = new Musteri
        {
            Id = _mevcut?.Id ?? 0,
            TcKimlikNo = txtTc.Text.Trim(),
            Ad = txtAd.Text,
            Soyad = txtSoyad.Text,
            DogumTarihi = dtDogum.Value.Date,
            Telefon = txtTelefon.Text,
            Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text,
            Adres = string.IsNullOrWhiteSpace(txtAdres.Text) ? null : txtAdres.Text
        };

        var sonuc = _mevcut == null
            ? await _servis.EkleAsync(m)
            : await _servis.GuncelleAsync(m);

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
