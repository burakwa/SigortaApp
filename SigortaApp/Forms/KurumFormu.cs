using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class KurumFormu : Form
{
    private readonly KurumService _servis = new();
    private readonly Kurum? _mevcut;

    public KurumFormu() : this(null)
    {
    }

    public KurumFormu(Kurum? mevcut)
    {
        _mevcut = mevcut;
        InitializeComponent();

        bool yeni = mevcut == null;
        Text = yeni ? "Yeni Kurum" : "Kurumu Düzenle";
        lblBaslik.Text = Text;
        lblAlt.Text = yeni
            ? "Anlaşmalı kurumun bilgilerini ve sözleşme koşullarını girin."
            : "Kurumun bilgilerini ve sözleşme koşullarını güncelleyin.";

        dtBaslangic.Value = DateTime.Today;
        dtBitis.Value = DateTime.Today.AddYears(1);
        cmbTur.SelectedIndex = 0;

        if (mevcut != null)
        {
            txtAd.Text = mevcut.Ad;
            cmbTur.SelectedIndex = (int)mevcut.Tur;
            txtSehir.Text = mevcut.Sehir;
            txtTelefon.Text = mevcut.Telefon;
            numIndirim.Value = Math.Clamp(mevcut.IndirimOrani, numIndirim.Minimum, numIndirim.Maximum);
            dtBaslangic.Value = mevcut.SozlesmeBaslangic;
            if (mevcut.SozlesmeBitis.HasValue)
            {
                dtBitis.Value = mevcut.SozlesmeBitis.Value;
                dtBitis.Checked = true;
            }
            else
            {
                dtBitis.Checked = false;
            }
            chkAktif.Checked = mevcut.Aktif;
            txtNotlar.Text = mevcut.Notlar ?? "";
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

        var kurum = new Kurum
        {
            Id = _mevcut?.Id ?? 0,
            Ad = txtAd.Text,
            Tur = (KurumTuru)Math.Max(0, cmbTur.SelectedIndex),
            Sehir = txtSehir.Text,
            Telefon = txtTelefon.Text,
            IndirimOrani = numIndirim.Value,
            SozlesmeBaslangic = dtBaslangic.Value.Date,
            SozlesmeBitis = dtBitis.Checked ? dtBitis.Value.Date : null,
            Aktif = chkAktif.Checked,
            Notlar = txtNotlar.Text
        };

        btnKaydet.Enabled = false;
        var sonuc = _mevcut == null
            ? await _servis.EkleAsync(kurum)
            : await _servis.GuncelleAsync(kurum);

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
