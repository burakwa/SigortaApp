using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class PoliceDetayPenceresi : Form
{
    private readonly PoliceService _servis = new();
    private readonly OdemeService _odemeServis = new();
    private readonly int _policeId;
    private PoliceDetay? _detay;
    private int _sekme;
    private bool _islemde;

    public PoliceDetayPenceresi() : this(0) { }

    public PoliceDetayPenceresi(int policeId)
    {
        _policeId = policeId;
        InitializeComponent();
        Tema.FormUygula(this);
        Tema.GridUygula(gridIcerik);
        gridIcerik.CellFormatting += GridIcerik_CellFormatting;
        gridIcerik.CellDoubleClick += GridIcerik_CellDoubleClick;
        gridIcerik.SelectionChanged += (_, _) => TahsilButonGuncelle();
        btnTeminatlar.Click += (_, _) => Sekme(0);
        btnAile.Click += (_, _) => Sekme(1);
        btnZeyiller.Click += (_, _) => Sekme(2);
        btnHasarlar.Click += (_, _) => Sekme(3);
        btnOdemeler.Click += (_, _) => Sekme(4);
        btnTahsilEt.Click += async (_, _) => await TahsilIslemiAsync();
        btnDuzenle.Click += async (_, _) => await DuzenleAsync();
        btnTeklifeCevir.Click += async (_, _) => await TeklifeCevirAsync();
        btnYenile.Click += async (_, _) => await YenileAsync();
        btnZeyil.Click += async (_, _) => await ZeyilEkleAsync();
        btnIptal.Click += async (_, _) => await IptalEtAsync();
        btnKapat.Click += (_, _) => Close();
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape) Close();
        };
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await YukleAsync();
    }

    public async Task YukleAsync()
    {
        var detay = await _servis.DetayGetirAsync(_policeId);
        if (detay == null)
        {
            MessageBox.Show(this, "Poliçe bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Close();
            return;
        }

        _detay = detay;
        var p = detay.Police;

        Text = $"Poliçe Detayı · {p.PoliceNo}";
        lblBaslik.Text = p.PoliceNo;
        lblAlt.Text = $"{detay.Musteri.AdSoyad}  ·  {detay.UrunAdi}  ·  {detay.DurumMetni}";

        kartPrim.Deger = $"{p.Prim:N2} ₺";
        kartPrim.Alt = $"Net {p.NetPrim:N2} ₺ + Vergi {p.VergiTutari:N2} ₺";

        switch (detay.DurumMetni)
        {
            case "Aktif":
                kartSure.Deger = $"{Math.Max(0, detay.KalanGun)} gün";
                kartSure.Alt = $"{p.BitisTarihi:dd.MM.yyyy} tarihine kadar";
                break;
            case "Teklif":
                kartSure.Deger = "—";
                kartSure.Alt = "Teklif aşamasında";
                break;
            case "Süresi Dolmuş":
                kartSure.Deger = "0 gün";
                kartSure.Alt = $"{p.BitisTarihi:dd.MM.yyyy} tarihinde doldu";
                break;
            default:
                kartSure.Deger = "—";
                kartSure.Alt = detay.DurumMetni;
                break;
        }

        int aktifTeminat = detay.Teminatlar.Count(t => t.Aktif);
        kartTeminat.Deger = aktifTeminat.ToString();
        kartTeminat.Alt = $"{aktifTeminat} aktif / {detay.Teminatlar.Count} kayıt";
        kartAile.Deger = detay.AileBireyleri.Count.ToString();
        kartAile.Alt = detay.AileBireyleri.Count == 1 ? "poliçeye bağlı kişi" : "poliçeye bağlı kişi";

        btnTeminatlar.Text = $"Teminatlar ({detay.Teminatlar.Count})";
        btnAile.Text = $"Aile ({detay.AileBireyleri.Count})";
        btnZeyiller.Text = $"Zeyiller ({detay.Zeyiller.Count})";
        btnHasarlar.Text = $"Hasarlar ({detay.Hasarlar.Count})";
        btnOdemeler.Text = $"Ödemeler ({detay.Odemeler.Count})";

        bool teklif = p.Durum == PoliceDurumu.Teklif;
        bool bagli = p.Durum == PoliceDurumu.Bagli;
        bool aktif = bagli && p.BitisTarihi.Date >= DateTime.Today;

        btnDuzenle.Visible = teklif || bagli;
        btnTeklifeCevir.Visible = teklif;
        btnYenile.Visible = bagli;
        btnZeyil.Visible = bagli;
        btnIptal.Visible = aktif;

        Sekme(_sekme);
    }

    private void Sekme(int sira)
    {
        _sekme = sira;

        btnTeminatlar.Stil = sira == 0 ? ButonStili.Birincil : ButonStili.Ikincil;
        btnAile.Stil = sira == 1 ? ButonStili.Birincil : ButonStili.Ikincil;
        btnZeyiller.Stil = sira == 2 ? ButonStili.Birincil : ButonStili.Ikincil;
        btnHasarlar.Stil = sira == 3 ? ButonStili.Birincil : ButonStili.Ikincil;
        btnOdemeler.Stil = sira == 4 ? ButonStili.Birincil : ButonStili.Ikincil;
        btnTahsilEt.Visible = sira == 4;

        if (_detay == null) return;

        gridIcerik.DataSource = null;
        gridIcerik.Columns.Clear();

        switch (sira)
        {
            case 0:
            {
                EkleKolon("TeminatAdi", "TEMİNAT", 20, true);
                EkleKolon("Limit", "LİMİT", 12);
                EkleKolon("Kullanilan", "KULLANILAN", 12);
                EkleKolon("Kalan", "KALAN", 12);
                EkleKolon("KatilimPayi", "KATILIM PAYI", 10);
                EkleKolon("BeklemeSuresi", "BEKLEME", 10);
                EkleKolon("Istisnalar", "İSTİSNALAR", 12);
                EkleKolon("Durum", "DURUM", 12, true);
                gridIcerik.DataSource = _detay.Teminatlar;
                int aktif = _detay.Teminatlar.Count(t => t.Aktif);
                lblBilgi.Text = _detay.Teminatlar.Count == 0
                    ? "Bu poliçeye tanımlı teminat yok."
                    : $"{_detay.Teminatlar.Count} teminat  ·  {aktif} aktif";
                break;
            }
            case 1:
            {
                EkleKolon("YakinlikMetni", "YAKINLIK", 16);
                EkleKolon("AdSoyad", "AD SOYAD", 28, true);
                EkleKolon("TcKimlikNo", "T.C. KİMLİK NO", 22);
                EkleKolon("DogumTarihi", "DOĞUM TARİHİ", 16, false, "dd.MM.yyyy");
                EkleKolon("Yas", "YAŞ", 8);
                gridIcerik.DataSource = _detay.AileBireyleri;
                bool aileYonetilebilir = _detay.Police.Durum == PoliceDurumu.Bagli;
                lblBilgi.Text = _detay.AileBireyleri.Count == 0
                    ? (aileYonetilebilir
                        ? "Poliçeye bağlı aile bireyi yok. Eklemek için çift tıklayın."
                        : "Poliçeye bağlı aile bireyi yok.")
                    : aileYonetilebilir
                        ? $"{_detay.AileBireyleri.Count} aile bireyi  ·  Yönetmek için çift tıklayın"
                        : $"{_detay.AileBireyleri.Count} aile bireyi";
                break;
            }
            case 2:
            {
                EkleKolon("ZeyilNo", "ZEYİL NO", 10);
                EkleKolon("TurMetni", "TÜR", 20, true);
                EkleKolon("YururlukTarihi", "YÜRÜRLÜK", 15, false, "dd.MM.yyyy");
                EkleKolon("Aciklama", "AÇIKLAMA", 37);
                EkleKolon("PrimFarkiMetni", "PRİM FARKI", 18, true);
                gridIcerik.DataSource = _detay.Zeyiller;
                lblBilgi.Text = _detay.Zeyiller.Count == 0
                    ? "Bu poliçeye ait zeyil kaydı yok."
                    : $"{_detay.Zeyiller.Count} zeyil kaydı";
                break;
            }
            case 3:
            {
                EkleKolon("HasarTarihi", "HASAR TARİHİ", 13, false, "dd.MM.yyyy");
                EkleKolon("TeminatAdi", "TEMİNAT", 16, true);
                EkleKolon("Aciklama", "AÇIKLAMA", 38);
                EkleKolon("Tutar", "TUTAR (₺)", 17, false, "N2");
                EkleKolon("Durum", "DURUM", 16, true);
                gridIcerik.DataSource = _detay.Hasarlar;
                lblBilgi.Text = _detay.Hasarlar.Count == 0
                    ? "Bu poliçeye bağlı hasar kaydı yok."
                    : $"{_detay.Hasarlar.Count} hasar kaydı";
                break;
            }
            default:
            {
                EkleKolon("TaksitNo", "TAKSİT", 12, true);
                EkleKolon("VadeTarihi", "VADE", 20, false, "dd.MM.yyyy");
                EkleKolon("Tutar", "TUTAR (₺)", 22, true, "N2");
                EkleKolon("Durum", "DURUM", 20, true);
                EkleKolon("OdemeTarihiMetni", "ÖDEME TARİHİ", 26);
                gridIcerik.DataSource = _detay.Odemeler;
                OdemeBilgiGuncelle();
                break;
            }
        }

        gridIcerik.ClearSelection();
        TahsilButonGuncelle();
    }

    private void OdemeBilgiGuncelle()
    {
        if (_detay == null) return;
        if (_detay.Odemeler.Count == 0)
        {
            lblBilgi.Text = "Bu poliçe için ödeme planı yok.";
            return;
        }

        string metin = $"{_detay.Odemeler.Count} taksit  ·  Tahsil edilen {_detay.OdenenTutar:N2} ₺  ·  Kalan {_detay.KalanTaksitTutari:N2} ₺";
        if (_detay.GecikmisTaksitSayisi > 0)
            metin += $"  ·  {_detay.GecikmisTaksitSayisi} gecikmiş taksit";
        lblBilgi.Text = metin;
    }

    private void TahsilButonGuncelle()
    {
        var satir = _sekme == 4 && gridIcerik.CurrentRow?.DataBoundItem is OdemeSatiri o ? o : null;
        bool yapilabilir = satir != null
                           && _detay != null
                           && _detay.Police.Durum == PoliceDurumu.Bagli
                           && !_islemde;

        btnTahsilEt.Enabled = yapilabilir;
        btnTahsilEt.Text = satir?.OdendiMi == true ? "Geri Al" : "Tahsil Et";
        btnTahsilEt.Stil = satir?.OdendiMi == true ? ButonStili.Ikincil : ButonStili.Birincil;
    }

    private async Task TahsilIslemiAsync()
    {
        if (_detay == null || _islemde) return;
        if (gridIcerik.CurrentRow?.DataBoundItem is not OdemeSatiri satir) return;

        if (_detay.Police.Durum != PoliceDurumu.Bagli)
        {
            MessageBox.Show(this, "Tahsilat yalnızca bağlı durumdaki poliçelerde yapılabilir.",
                "Ödemeler", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string soru = satir.OdendiMi
            ? $"{satir.TaksitNo}. taksitin tahsilatı geri alınacak ({satir.Tutar:N2} ₺). Devam edilsin mi?"
            : $"{satir.TaksitNo}. taksit tahsil edilecek ({satir.Tutar:N2} ₺). Devam edilsin mi?";
        var cevap = MessageBox.Show(this, soru,
            satir.OdendiMi ? "Tahsilatı Geri Al" : "Tahsilat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes) return;

        await IslemYapAsync(() => satir.OdendiMi
                ? _odemeServis.TahsilatiGeriAlAsync(satir.Id)
                : _odemeServis.TahsilEtAsync(satir.Id),
            satir.OdendiMi ? "Tahsilat Geri Alındı" : "Tahsilat");
    }

    private void EkleKolon(string ozellik, string baslik, float agirlik, bool kalin = false, string? bicim = null)
    {
        var kolon = new DataGridViewTextBoxColumn
        {
            Name = "col" + ozellik,
            DataPropertyName = ozellik,
            HeaderText = baslik,
            FillWeight = agirlik,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (kalin) kolon.DefaultCellStyle.Font = Tema.Kalin;
        if (bicim != null) kolon.DefaultCellStyle.Format = bicim;
        gridIcerik.Columns.Add(kolon);
    }

    private void GridIcerik_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || _detay == null) return;
        string ozellik = gridIcerik.Columns[e.ColumnIndex].DataPropertyName;

        if (ozellik == "Durum")
        {
            if (_sekme == 0)
            {
                e.CellStyle.ForeColor = string.Equals(e.Value?.ToString(), "Aktif", StringComparison.Ordinal)
                    ? Tema.Basari : Tema.MetinSoluk;
            }
            else if (_sekme == 3)
            {
                e.CellStyle.ForeColor = Tema.HasarDurumRengi(e.Value?.ToString() ?? "");
            }
            else if (_sekme == 4)
            {
                string durum = e.Value?.ToString() ?? "";
                e.CellStyle.ForeColor = durum switch
                {
                    "Ödendi" => Tema.Basari,
                    "Gecikti" => Tema.Tehlike,
                    _ => Tema.Uyari
                };
                e.CellStyle.Font = Tema.Kalin;
            }
        }
        else if (_sekme == 2 && ozellik == "PrimFarkiMetni")
        {
            string metin = e.Value?.ToString() ?? "";
            e.CellStyle.ForeColor = metin.StartsWith("-") ? Tema.Tehlike : Tema.Basari;
        }
        else if (_sekme == 4 && ozellik == "VadeTarihi"
                 && e.RowIndex < _detay.Odemeler.Count
                 && !_detay.Odemeler[e.RowIndex].OdendiMi
                 && _detay.Odemeler[e.RowIndex].VadeTarihi.Date < DateTime.Today)
        {
            e.CellStyle.ForeColor = Tema.Tehlike;
        }
    }

    private async void GridIcerik_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || _detay == null) return;
        if (_sekme != 1) return;
        if (_detay.Police.Durum != PoliceDurumu.Bagli)
        {
            MessageBox.Show(this, "Aile bireyleri yalnızca bağlı durumdaki poliçelerde yönetilebilir.",
                "Aile Bireyleri", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var pencere = new AileBireyleriPenceresi(_policeId, _detay.Police.PoliceNo, _detay.Musteri.AdSoyad);
        pencere.ShowDialog(this);
        await YukleAsync();
    }

    private async Task DuzenleAsync()
    {
        if (_detay == null || _islemde) return;
        using var form = new PoliceFormu(_detay.Police);
        if (form.ShowDialog(this) == DialogResult.OK)
            await YukleAsync();
    }

    private async Task TeklifeCevirAsync()
    {
        if (_detay == null || _islemde) return;
        var cevap = MessageBox.Show(this,
            "Teklif poliçeye dönüştürülecek, yeni poliçe numarası verilecek ve teminatlar yüklenecek. Devam edilsin mi?",
            "Poliçeleştir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes) return;

        await IslemYapAsync(() => _servis.TeklifeCevirAsync(_policeId), "Poliçeleştirildi");
    }

    private async Task YenileAsync()
    {
        if (_detay == null || _islemde) return;
        var cevap = MessageBox.Show(this,
            $"Poliçe bir sonraki dönem için yenilenecek ve yeni bir poliçe oluşturulacak.\n\n{BitisTarihiMetni()} Mevcut poliçe 'Yenilendi' durumuna geçecek. Devam edilsin mi?",
            "Poliçeyi Yenile", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes) return;

        await IslemYapAsync(() => _servis.YenileAsync(_policeId), "Poliçe Yenilendi");
    }

    private string BitisTarihiMetni()
    {
        if (_detay == null) return "";
        var bas = _detay.Police.BitisTarihi.Date;
        return $"Yeni dönem: {bas:dd.MM.yyyy} – {bas.AddYears(1):dd.MM.yyyy}";
    }

    private async Task ZeyilEkleAsync()
    {
        if (_detay == null || _islemde) return;
        using var form = new ZeyilFormu(_policeId);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            _sekme = 2;
            await YukleAsync();
        }
    }

    private async Task IptalEtAsync()
    {
        if (_detay == null || _islemde) return;
        using var form = new IptalFormu(_policeId);
        if (form.ShowDialog(this) == DialogResult.OK)
            await YukleAsync();
    }

    private async Task IslemYapAsync(Func<Task<Sonuc>> islem, string baslik)
    {
        if (_islemde) return;
        _islemde = true;
        pnlAksiyonlar.Enabled = false;
        TahsilButonGuncelle();
        try
        {
            var sonuc = await islem();
            if (!sonuc.Basarili)
            {
                MessageBox.Show(this, sonuc.Mesaj, "İşlem tamamlanamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(this, sonuc.Mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
            await YukleAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _islemde = false;
            if (!IsDisposed)
            {
                pnlAksiyonlar.Enabled = true;
                TahsilButonGuncelle();
            }
        }
    }
}
