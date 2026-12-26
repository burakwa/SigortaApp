using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class ProvizyonFormu : Form
{
    private readonly ProvizyonService _servis = new();
    private readonly KurumService _kurumServis = new();
    private readonly Provizyon? _mevcut;
    private int _teminatSurum;
    private bool _teminatYukleniyor;

    public ProvizyonFormu() : this(null, null)
    {
    }

    public ProvizyonFormu(Provizyon? mevcut = null, string? policeGorunum = null)
    {
        _mevcut = mevcut;
        InitializeComponent();

        bool yeni = mevcut == null;
        Text = yeni ? "Yeni Provizyon" : "Provizyonu Düzenle";
        lblBaslik.Text = Text;
        lblAlt.Text = yeni
            ? "Poliçe, teminat ve tahmini tutar bilgilerini girerek ön onay talebi oluşturun."
            : "Bekleyen provizyon talebini güncelleyin veya sonuçlandırın.";

        cmbPolice.Visible = yeni;
        txtPolice.Visible = !yeni;
        lblDonem.Visible = yeni;
        pnlKarar.Visible = !yeni;

        dtTalep.MaxDate = DateTime.Today;
        dtTalep.Value = DateTime.Today;
        dtGecerlilik.Value = DateTime.Today.AddDays(15);
        cmbDurum.SelectedIndex = 0;

        if (mevcut != null)
        {
            txtPolice.Text = policeGorunum ?? "";
            dtTalep.Value = mevcut.TalepTarihi;
            dtGecerlilik.Value = mevcut.GecerlilikBitis;
            numTahmini.Value = Math.Clamp(mevcut.TahminiTutar, numTahmini.Minimum, numTahmini.Maximum);
            txtAciklama.Text = mevcut.Aciklama;
            cmbDurum.SelectedIndex = (int)mevcut.Durum;
            OnaylananDurumGuncelle();
            numOnaylanan.Value = Math.Clamp(mevcut.OnaylananTutar ?? mevcut.TahminiTutar,
                numOnaylanan.Minimum, numOnaylanan.Maximum);
        }
        else
        {
            numOnaylanan.Value = Math.Clamp(numTahmini.Value, numOnaylanan.Minimum, numOnaylanan.Maximum);
            OnaylananDurumGuncelle();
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
        cmbDurum.SelectedIndexChanged += (_, _) => OnaylananDurumGuncelle();
        numTahmini.ValueChanged += (_, _) =>
        {
            if (cmbDurum.SelectedIndex == (int)ProvizyonDurumu.Onaylandi)
                numOnaylanan.Value = Math.Min(numOnaylanan.Maximum, numTahmini.Value);
        };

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
            await KurumlariYukleAsync(_mevcut.KurumId);
            return;
        }

        var secenekler = await _servis.PoliceSecenekleriGetirAsync();
        _teminatYukleniyor = true;
        cmbPolice.DataSource = secenekler;
        cmbPolice.SelectedIndex = -1;
        _teminatYukleniyor = false;

        await TeminatSecenekleriniYukleAsync(0);
        await KurumlariYukleAsync(null);

        if (secenekler.Count == 0)
        {
            lblHata.Text = "Provizyon oluşturmak için önce bağlı ve süresi dolmamış bir poliçe olmalıdır.";
            btnKaydet.Enabled = false;
        }
    }

    private void OnaylananDurumGuncelle()
    {
        bool onaylandi = cmbDurum.SelectedIndex == (int)ProvizyonDurumu.Onaylandi;
        bool oncekiDurum = numOnaylanan.Enabled;
        numOnaylanan.Enabled = onaylandi;

        if (onaylandi && !oncekiDurum)
            numOnaylanan.Value = Math.Clamp(numTahmini.Value, numOnaylanan.Minimum, numOnaylanan.Maximum);
    }

    private async Task KurumlariYukleAsync(int? secilecekId)
    {
        var secenekler = await _kurumServis.SecenekleriGetirAsync(secilecekId ?? 0);
        if (IsDisposed) return;

        var liste = new List<Secenek>
        {
            new() { Id = 0, Gorunum = "Kurum seçilmedi (isteğe bağlı)" }
        };
        liste.AddRange(secenekler);

        cmbKurum.DataSource = liste;
        cmbKurum.SelectedValue = secilecekId ?? 0;
        if (cmbKurum.SelectedIndex < 0) cmbKurum.SelectedIndex = 0;
    }

    private async Task TeminatSecenekleriniYukleAsync(int policeId, int haricProvizyonId = 0, int? secilecekId = null)
    {
        int surum = ++_teminatSurum;
        List<TeminatSecenegi> secenekler = policeId > 0
            ? await _servis.TeminatSecenekleriAsync(policeId, haricProvizyonId, secilecekId)
            : new List<TeminatSecenegi>();

        if (IsDisposed || surum != _teminatSurum) return;

        var liste = new List<TeminatSecenegi>
        {
            new() { Id = 0, Gorunum = "Teminat seçin" }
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
            lblTeminatBilgi.Text = "Provizyon için bir teminat seçmelisiniz.";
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

        if (cmbTeminat.SelectedItem is not TeminatSecenegi seciliTeminat || seciliTeminat.Id == 0)
        {
            lblHata.Text = "Listeden bir teminat seçin.";
            return;
        }

        int? kurumId = cmbKurum.SelectedItem is Secenek seciliKurum && seciliKurum.Id > 0
            ? seciliKurum.Id
            : null;

        var durum = _mevcut == null
            ? ProvizyonDurumu.Beklemede
            : (ProvizyonDurumu)Math.Max(0, cmbDurum.SelectedIndex);

        var p = new Provizyon
        {
            Id = _mevcut?.Id ?? 0,
            PoliceId = policeId,
            PoliceTeminatiId = seciliTeminat.Id,
            KurumId = kurumId,
            TalepTarihi = dtTalep.Value.Date,
            GecerlilikBitis = dtGecerlilik.Value.Date,
            TahminiTutar = numTahmini.Value,
            OnaylananTutar = durum == ProvizyonDurumu.Onaylandi ? numOnaylanan.Value : null,
            Durum = durum,
            Aciklama = txtAciklama.Text
        };

        btnKaydet.Enabled = false;
        var sonuc = _mevcut == null
            ? await _servis.EkleAsync(p)
            : await _servis.GuncelleAsync(p);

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
