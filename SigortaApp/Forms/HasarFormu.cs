using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class HasarFormu : Form
{
    private readonly HasarService _servis = new();
    private readonly PoliceService _policeServis = new();
    private readonly Hasar? _mevcut;
    private int _teminatSurum;
    private bool _teminatYukleniyor;

    public HasarFormu() : this(null, null)
    {
    }

    public HasarFormu(Hasar? mevcut = null, string? policeGorunum = null)
    {
        _mevcut = mevcut;
        InitializeComponent();

        bool yeni = mevcut == null;
        Text = yeni ? "Yeni Hasar" : "Hasarı Düzenle";
        lblBaslik.Text = Text;
        lblAlt.Text = yeni
            ? "Poliçe, teminat ve hasar bilgilerini girerek yeni kayıt oluşturun."
            : "Hasar kaydının bilgilerini ve durumunu güncelleyin.";

        cmbPolice.Visible = yeni;
        txtPolice.Visible = !yeni;
        lblDonem.Visible = yeni;

        dtHasar.MaxDate = DateTime.Today;
        dtHasar.Value = DateTime.Today;
        cmbDurum.SelectedIndex = 0;

        if (mevcut != null)
        {
            txtPolice.Text = policeGorunum ?? "";
            dtHasar.Value = mevcut.HasarTarihi;
            numTutar.Value = Math.Min(numTutar.Maximum, mevcut.Tutar);
            txtAciklama.Text = mevcut.Aciklama;
            cmbDurum.SelectedIndex = (int)mevcut.Durum;
            lblDurumEtiket.Visible = true;
            cmbDurum.Visible = true;
        }
        else
        {
            lblDurumEtiket.Visible = false;
            cmbDurum.Visible = false;
        }

        cmbPolice.SelectedIndexChanged += async (_, _) =>
        {
            if (_teminatYukleniyor) return;

            lblDonem.Text = cmbPolice.SelectedItem is PoliceSecenegi s
                ? $"Poliçe dönemi: {s.Baslangic:dd.MM.yyyy} – {s.Bitis:dd.MM.yyyy}"
                : "";

            if (_mevcut == null)
                await TeminatSecenekleriniYukleAsync(cmbPolice.SelectedItem is PoliceSecenegi secili ? secili.Id : 0);
        };

        cmbTeminat.SelectedIndexChanged += (_, _) => TeminatBilgiGuncelle();

        btnKaydet.Click += Kaydet_Click;
        btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;

        Tema.FormUygula(this);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        if (_mevcut != null)
        {
            await TeminatSecenekleriniYukleAsync(_mevcut.PoliceId, _mevcut.Id, _mevcut.PoliceTeminatiId);
            return;
        }

        var secenekler = await _policeServis.HasarIcinSecenekleriGetirAsync();
        _teminatYukleniyor = true;
        cmbPolice.DataSource = secenekler;
        cmbPolice.SelectedIndex = -1;
        _teminatYukleniyor = false;

        await TeminatSecenekleriniYukleAsync(0);

        if (secenekler.Count == 0)
        {
            lblHata.Text = "Hasar eklemek için önce bir poliçe oluşturmalısınız.";
            btnKaydet.Enabled = false;
        }
    }

    private async Task TeminatSecenekleriniYukleAsync(int policeId, int haricHasarId = 0, int? secilecekId = null)
    {
        int surum = ++_teminatSurum;
        List<TeminatSecenegi> secenekler = policeId > 0
            ? await _servis.TeminatSecenekleriAsync(policeId, haricHasarId, secilecekId)
            : new List<TeminatSecenegi>();

        if (IsDisposed || surum != _teminatSurum) return;

        var liste = new List<TeminatSecenegi>
        {
            new() { Id = 0, Gorunum = "Teminat seçilmedi (isteğe bağlı)" }
        };
        liste.AddRange(secenekler);

        _teminatYukleniyor = true;
        cmbTeminat.DataSource = liste;
        cmbTeminat.SelectedValue = secilecekId ?? 0;
        if (cmbTeminat.SelectedIndex < 0) cmbTeminat.SelectedIndex = 0;
        _teminatYukleniyor = false;

        TeminatBilgiGuncelle();
    }

    private void TeminatBilgiGuncelle()
    {
        if (cmbTeminat.SelectedItem is not TeminatSecenegi t || t.Id == 0)
        {
            lblTeminatBilgi.Text = "Teminat seçilmezse hasar teminatsız kaydedilir; limit ve bekleme süresi kontrolü uygulanmaz.";
            return;
        }

        lblTeminatBilgi.Text = t.BilgiMetni;
    }

    private async void Kaydet_Click(object? sender, EventArgs e)
    {
        lblHata.Text = "";

        int policeId;
        if (_mevcut != null)
        {
            policeId = _mevcut.PoliceId;
        }
        else if (cmbPolice.SelectedItem is PoliceSecenegi secili)
        {
            policeId = secili.Id;
        }
        else
        {
            lblHata.Text = "Listeden bir poliçe seçin.";
            return;
        }

        int? teminatId = cmbTeminat.SelectedItem is TeminatSecenegi seciliTeminat && seciliTeminat.Id > 0
            ? seciliTeminat.Id
            : null;

        btnKaydet.Enabled = false;

        var h = new Hasar
        {
            Id = _mevcut?.Id ?? 0,
            PoliceId = policeId,
            PoliceTeminatiId = teminatId,
            HasarTarihi = dtHasar.Value.Date,
            Tutar = numTutar.Value,
            Aciklama = txtAciklama.Text,
            Durum = _mevcut == null ? HasarDurumu.Beklemede : (HasarDurumu)cmbDurum.SelectedIndex
        };

        var sonuc = _mevcut == null
            ? await _servis.EkleAsync(h)
            : await _servis.GuncelleAsync(h);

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
