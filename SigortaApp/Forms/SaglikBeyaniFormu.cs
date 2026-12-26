using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class SaglikBeyaniFormu : Form
{
    private readonly SaglikBeyaniService _servis = new();
    private readonly int _musteriId;

    public SaglikBeyaniFormu() : this(0, null)
    {
    }

    public SaglikBeyaniFormu(int musteriId, string? musteriAdSoyad = null)
    {
        _musteriId = musteriId;
        InitializeComponent();

        lblAlt.Text = string.IsNullOrWhiteSpace(musteriAdSoyad)
            ? "Müşterinin sağlık bilgilerini ve risk değerlendirmesini görüntüleyin."
            : $"{musteriAdSoyad} · Sağlık bilgileri ve risk değerlendirmesi";

        numBoy.Value = 170;
        numKilo.Value = 70;
        chkSigara.Checked = false;
        chkKronik.Checked = false;
        chkIlac.Checked = false;
        chkAmeliyat.Checked = false;
        chkAlerji.Checked = false;
        chkAile.Checked = false;

        EventHandler degisti = (_, _) => OzetGuncelle();
        numBoy.ValueChanged += degisti;
        numKilo.ValueChanged += degisti;
        chkSigara.CheckedChanged += degisti;
        chkKronik.CheckedChanged += degisti;
        chkIlac.CheckedChanged += degisti;
        chkAmeliyat.CheckedChanged += degisti;
        chkAlerji.CheckedChanged += degisti;
        chkAile.CheckedChanged += degisti;

        btnKaydet.Click += Kaydet_Click;
        btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;

        OzetGuncelle();
        Tema.FormUygula(this);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (_musteriId <= 0)
        {
            lblHata.Text = "Müşteri bulunamadı.";
            btnKaydet.Enabled = false;
            return;
        }

        var beyan = await _servis.GetirAsync(_musteriId);
        if (IsDisposed) return;
        if (beyan == null)
        {
            OzetGuncelle();
            return;
        }

        numBoy.Value = Math.Clamp((decimal)beyan.BoyCm, numBoy.Minimum, numBoy.Maximum);
        numKilo.Value = Math.Clamp(beyan.KiloKg, numKilo.Minimum, numKilo.Maximum);
        chkSigara.Checked = beyan.SigaraKullaniyor;
        chkKronik.Checked = beyan.KronikHastalikVar;
        chkIlac.Checked = beyan.DuzenliIlacKullaniyor;
        chkAmeliyat.Checked = beyan.GecirilmisAmeliyatVar;
        chkAlerji.Checked = beyan.AlerjiVar;
        chkAile.Checked = beyan.AileGecmisiVar;
        txtAciklama.Text = beyan.Aciklama ?? "";
        OzetGuncelle();
    }

    private SaglikBeyani GeciciBeyan() => new()
    {
        MusteriId = _musteriId,
        BoyCm = (int)numBoy.Value,
        KiloKg = numKilo.Value,
        SigaraKullaniyor = chkSigara.Checked,
        KronikHastalikVar = chkKronik.Checked,
        DuzenliIlacKullaniyor = chkIlac.Checked,
        GecirilmisAmeliyatVar = chkAmeliyat.Checked,
        AlerjiVar = chkAlerji.Checked,
        AileGecmisiVar = chkAile.Checked
    };

    private void OzetGuncelle()
    {
        var b = GeciciBeyan();
        lblVkiDeger.Text = b.VkiMetni;
        lblRiskDeger.Text = b.RiskMetni;
        lblRiskDeger.ForeColor = b.RiskSeviyesi switch
        {
            "Düşük" => Tema.Basari,
            "Orta" => Tema.Uyari,
            _ => Tema.Tehlike
        };
    }

    private async void Kaydet_Click(object? sender, EventArgs e)
    {
        lblHata.Text = "";
        if (_musteriId <= 0)
        {
            lblHata.Text = "Müşteri bulunamadı.";
            return;
        }

        var beyan = GeciciBeyan();
        beyan.Aciklama = txtAciklama.Text;

        btnKaydet.Enabled = false;
        var sonuc = await _servis.KaydetAsync(beyan);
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
