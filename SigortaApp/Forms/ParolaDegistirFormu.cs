using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class ParolaDegistirFormu : Form
{
    private readonly KullaniciService _servis = new();
    private readonly int _kullaniciId;

    public ParolaDegistirFormu() : this(0)
    {
    }

    public ParolaDegistirFormu(int kullaniciId)
    {
        _kullaniciId = kullaniciId;
        InitializeComponent();

        btnKaydet.Click += Kaydet_Click;
        btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;

        Tema.FormUygula(this);
    }

    private async void Kaydet_Click(object? sender, EventArgs e)
    {
        lblHata.Text = "";
        if (txtYeni.Text != txtYeniTekrar.Text)
        {
            lblHata.Text = "Yeni parola ve tekrarı aynı olmalı.";
            txtYeniTekrar.Focus();
            return;
        }

        btnKaydet.Enabled = false;
        try
        {
            var sonuc = await _servis.ParolaDegistirAsync(_kullaniciId, txtMevcut.Text, txtYeni.Text);
            if (sonuc.Basarili)
            {
                DialogResult = DialogResult.OK;
                return;
            }

            lblHata.Text = sonuc.Mesaj;
        }
        finally
        {
            if (!IsDisposed) btnKaydet.Enabled = true;
        }
    }
}
