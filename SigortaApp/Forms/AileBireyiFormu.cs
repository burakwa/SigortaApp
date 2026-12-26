using SigortaApp.Helpers;
using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class AileBireyiFormu : Form
{
    private readonly AileBireyiService _servis = new();
    private readonly int _policeId;
    private readonly AileBireyi? _mevcut;

    public AileBireyiFormu() : this(0, null)
    {
    }

    public AileBireyiFormu(int policeId, AileBireyi? mevcut = null)
    {
        _policeId = policeId;
        _mevcut = mevcut;
        InitializeComponent();

        Text = mevcut == null ? "Aile Bireyi Ekle" : "Aile Bireyini Düzenle";
        lblBaslik.Text = Text;
        lblAlt.Text = mevcut == null
            ? "Poliçeye eklenecek aile bireyinin bilgilerini girin."
            : "Aile bireyinin bilgilerini güncelleyin.";
        dtDogum.MaxDate = DateTime.Today;
        cmbYakinlik.SelectedIndex = 1;

        if (mevcut != null)
        {
            cmbYakinlik.SelectedIndex = (int)mevcut.Yakinlik;
            txtTc.Text = mevcut.TcKimlikNo;
            txtAd.Text = mevcut.Ad;
            txtSoyad.Text = mevcut.Soyad;
            dtDogum.Value = mevcut.DogumTarihi;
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

        var a = new AileBireyi
        {
            Id = _mevcut?.Id ?? 0,
            PoliceId = _policeId,
            Yakinlik = (Yakinlik)cmbYakinlik.SelectedIndex,
            TcKimlikNo = txtTc.Text,
            Ad = txtAd.Text,
            Soyad = txtSoyad.Text,
            DogumTarihi = dtDogum.Value.Date
        };

        var sonuc = _mevcut == null
            ? await _servis.EkleAsync(a)
            : await _servis.GuncelleAsync(a);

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
