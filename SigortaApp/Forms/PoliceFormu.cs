using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class PoliceFormu : Form
{
    private readonly PoliceService _servis = new();
    private readonly MusteriService _musteriServis = new();
    private readonly UrunService _urunServis = new();
    private readonly TarifeService _tarifeServis = new();
    private readonly Police? _mevcut;

    private bool _hazir;
    private bool _yukleniyor;
    private bool _hesaplaniyor;
    private int _hesapSurum;
    private decimal _vergiTutari;
    private decimal _toplamPrim;

    public PoliceFormu() : this(null)
    {
    }

    public PoliceFormu(Police? mevcut = null)
    {
        _mevcut = mevcut;
        InitializeComponent();

        Text = mevcut == null ? "Yeni Poliçe" : "Poliçeyi Düzenle";
        lblBaslik.Text = Text;
        lblAlt.Text = mevcut == null
            ? "Müşteri ve ürün bilgilerini girerek yeni poliçe veya teklif oluşturun."
            : mevcut.UrunId == null
                ? "Poliçe bilgilerini güncelleyin. Müşteri değiştirilemez; ürün ilk kez seçilebilir."
                : "Poliçe bilgilerini güncelleyin. Müşteri ve mevcut ürün değiştirilemez.";

        cmbMusteri.Enabled = mevcut == null;
        cmbUrun.Enabled = mevcut?.UrunId == null;
        chkTeklif.Visible = mevcut == null;
        lblTaksitEtiket.Visible = mevcut == null;
        numTaksit.Visible = mevcut == null;
        cmbTarifeGrubu.SelectedIndex = 0;

        if (mevcut == null)
        {
            dtBaslangic.Value = DateTime.Today;
            dtBitis.Value = DateTime.Today.AddYears(1);
        }
        else
        {
            txtPoliceNo.Text = mevcut.PoliceNo;
            dtBaslangic.Value = mevcut.BaslangicTarihi;
            dtBitis.Value = mevcut.BitisTarihi;
            numPrim.Value = Math.Min(numPrim.Maximum, Math.Max(numPrim.Minimum, mevcut.NetPrim > 0 ? mevcut.NetPrim : mevcut.Prim));
            _vergiTutari = mevcut.VergiTutari;
            _toplamPrim = mevcut.Prim;
            lblVergi.Text = $"{mevcut.VergiTutari:N2} ₺";
            lblVergiDetay.Text = "Kayıtlı poliçe vergisi";
            lblToplam.Text = $"{mevcut.Prim:N2} ₺";
        }

        btnHesapla.Click += async (_, _) => await TarifedenHesaplaAsync();
        btnKaydet.Click += Kaydet_Click;
        btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;
        dtBaslangic.ValueChanged += async (_, _) =>
        {
            if (_yukleniyor) return;
            if (_mevcut == null) dtBitis.Value = dtBaslangic.Value.AddYears(1);
            if (_hazir) await VergiGuncelleAsync();
        };
        numPrim.ValueChanged += async (_, _) =>
        {
            if (_hazir && !_hesaplaniyor) await VergiGuncelleAsync();
        };
        cmbUrun.SelectedIndexChanged += async (_, _) =>
        {
            if (_hazir && !_yukleniyor) await VergiGuncelleAsync();
        };
        chkTeklif.CheckedChanged += async (_, _) =>
        {
            if (!_hazir || _yukleniyor || _mevcut != null) return;
            var durum = chkTeklif.Checked ? PoliceDurumu.Teklif : PoliceDurumu.Bagli;
            txtPoliceNo.Text = await _servis.YeniPoliceNoAsync(durum);
        };
        AcceptButton = btnKaydet;
        CancelButton = btnIptal;

        Tema.FormUygula(this);
        chkTeklif.ForeColor = Tema.Metin;
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _yukleniyor = true;
        try
        {
            var musteriler = await _musteriServis.ListeleAsync();
            cmbMusteri.DataSource = musteriler;
            cmbMusteri.SelectedIndex = -1;

            var urunler = await _urunServis.ListeleAsync(sadeceAktif: true);
            if (_mevcut?.UrunId is int mevcutUrunId && urunler.All(u => u.Id != mevcutUrunId))
            {
                var eski = await _urunServis.GetirAsync(mevcutUrunId);
                if (eski != null) urunler.Add(eski);
            }
            var secenekler = urunler
                .Select(u => new Secenek { Id = u.Id, Gorunum = $"{u.Kod} · {u.Ad}" })
                .ToList();
            cmbUrun.DataSource = secenekler;
            cmbUrun.SelectedIndex = -1;

            if (_mevcut == null)
            {
                var durum = chkTeklif.Checked ? PoliceDurumu.Teklif : PoliceDurumu.Bagli;
                txtPoliceNo.Text = await _servis.YeniPoliceNoAsync(durum);
            }
            else
            {
                cmbMusteri.SelectedValue = _mevcut.MusteriId;
                if (_mevcut.UrunId.HasValue) cmbUrun.SelectedValue = _mevcut.UrunId.Value;
            }
        }
        finally
        {
            _yukleniyor = false;
            _hazir = true;
        }
    }

    private async Task VergiGuncelleAsync()
    {
        if (!_hazir) return;
        int surum = ++_hesapSurum;
        var urun = cmbUrun.SelectedItem as Secenek;
        decimal net = numPrim.Value;
        decimal vergi = 0;
        string detay = "";

        if (urun != null && net > 0)
        {
            var hesap = await _tarifeServis.VergiHesaplaAsync(urun.Id, net, dtBaslangic.Value.Date);
            if (surum != _hesapSurum) return;
            vergi = hesap.VergiTutari;
            detay = hesap.VergiDetayi;
        }
        else if (urun == null)
        {
            detay = "Ürün seçildiğinde vergi hesaplanır.";
        }
        else
        {
            detay = "Net prim girildiğinde vergi hesaplanır.";
        }

        if (IsDisposed) return;
        _vergiTutari = vergi;
        _toplamPrim = net + vergi;
        lblVergi.Text = $"{vergi:N2} ₺";
        lblVergiDetay.Text = detay;
        lblToplam.Text = $"{_toplamPrim:N2} ₺";
    }

    private async Task TarifedenHesaplaAsync()
    {
        lblHata.Text = "";
        if (cmbMusteri.SelectedItem is not Musteri musteri)
        {
            lblTarifeSonuc.ForeColor = Tema.Uyari;
            lblTarifeSonuc.Text = "Tarife hesaplamak için önce listeden bir müşteri seçin.";
            return;
        }
        if (cmbUrun.SelectedItem is not Secenek urun)
        {
            lblTarifeSonuc.ForeColor = Tema.Uyari;
            lblTarifeSonuc.Text = "Tarife hesaplamak için önce listeden bir ürün seçin.";
            return;
        }

        btnHesapla.Enabled = false;
        try
        {
            var grup = (TarifeGrubu)Math.Max(0, cmbTarifeGrubu.SelectedIndex);
            var hesap = await _tarifeServis.PrimOnerAsync(urun.Id, musteri.DogumTarihi, grup, dtBaslangic.Value.Date);
            if (IsDisposed) return;

            if (!hesap.TarifeBulundu)
            {
                lblTarifeSonuc.ForeColor = Tema.Uyari;
                lblTarifeSonuc.Text = "Bu yaş, grup ve başlangıç tarihi için tarife bulunamadı. Net primi elle girebilirsiniz.";
                await VergiGuncelleAsync();
                return;
            }

            _hesapSurum++;
            _hesaplaniyor = true;
            numPrim.Value = Math.Min(numPrim.Maximum, hesap.NetPrim);
            _hesaplaniyor = false;

            _vergiTutari = hesap.VergiTutari;
            _toplamPrim = hesap.ToplamPrim;
            lblVergi.Text = $"{hesap.VergiTutari:N2} ₺";
            lblVergiDetay.Text = hesap.VergiDetayi;
            lblToplam.Text = $"{hesap.ToplamPrim:N2} ₺";
            lblTarifeSonuc.ForeColor = Tema.Basari;
            lblTarifeSonuc.Text = $"Tarife uygulandı  ·  Net {hesap.NetPrim:N2} ₺ + Vergi {hesap.VergiTutari:N2} ₺";
        }
        finally
        {
            if (!IsDisposed) btnHesapla.Enabled = true;
        }
    }

    private async void Kaydet_Click(object? sender, EventArgs e)
    {
        lblHata.Text = "";

        if (cmbMusteri.SelectedItem is not Musteri secili)
        {
            lblHata.Text = "Listeden bir müşteri seçin.";
            return;
        }

        btnKaydet.Enabled = false;

        var urun = cmbUrun.SelectedItem as Secenek;
        decimal net = numPrim.Value;
        decimal vergi = _vergiTutari;

        if (_mevcut == null && urun != null && net > 0)
        {
            var hesap = await _tarifeServis.VergiHesaplaAsync(urun.Id, net, dtBaslangic.Value.Date);
            vergi = hesap.VergiTutari;
        }

        var p = new Police
        {
            Id = _mevcut?.Id ?? 0,
            MusteriId = secili.Id,
            UrunId = urun?.Id,
            PoliceNo = txtPoliceNo.Text,
            TanzimTarihi = _mevcut?.TanzimTarihi ?? DateTime.Now,
            BaslangicTarihi = dtBaslangic.Value.Date,
            BitisTarihi = dtBitis.Value.Date,
            NetPrim = net,
            VergiTutari = vergi,
            Prim = net + vergi,
            Durum = _mevcut?.Durum ?? (chkTeklif.Checked ? PoliceDurumu.Teklif : PoliceDurumu.Bagli)
        };

        var sonuc = _mevcut == null
            ? await _servis.EkleAsync(p, (int)numTaksit.Value)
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
