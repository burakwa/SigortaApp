using System.ComponentModel;
using SigortaApp.Forms;
using SigortaApp.Helpers;
using SigortaApp.Models;
using SigortaApp.Services;

namespace SigortaApp.UI;

public partial class KullanicilarSayfasi : UserControl, IYenilenebilirSayfa
{
    private readonly KullaniciService _servis = new();
    private readonly int _islemYapanId;
    private List<Kullanici> _tum = new();

    public KullanicilarSayfasi() : this(0)
    {
    }

    public KullanicilarSayfasi(int islemYapanId)
    {
        _islemYapanId = islemYapanId;
        InitializeComponent();

        Tema.GridUygula(gridKullanicilar);
        colKullaniciAdi.DefaultCellStyle.Font = Tema.Kalin;
        colAdSoyad.DefaultCellStyle.Font = Tema.Kalin;
        colOlusturma.DefaultCellStyle.Format = "dd.MM.yyyy";

        gridKullanicilar.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            string ozellik = gridKullanicilar.Columns[e.ColumnIndex].DataPropertyName;
            if (ozellik == "DurumMetni")
            {
                e.CellStyle.Font = Tema.Kalin;
                e.CellStyle.ForeColor = string.Equals(e.Value?.ToString(), "Aktif", StringComparison.Ordinal)
                    ? Tema.Basari : Tema.MetinSoluk;
            }
            else if (ozellik == "RolMetni")
            {
                e.CellStyle.Font = Tema.Kalin;
                e.CellStyle.ForeColor = string.Equals(e.Value?.ToString(), "Yönetici", StringComparison.Ordinal)
                    ? Tema.Birincil : Tema.MetinSoluk;
            }
        };

        btnYeni.Click += async (_, _) => await YeniAsync();
        btnDuzenle.Click += async (_, _) => await DuzenleAsync();
        btnSil.Click += async (_, _) => await SilAsync();
        gridKullanicilar.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await DuzenleAsync();
        };
        gridKullanicilar.SelectionChanged += (_, _) => SecimGuncelle();
        araKullanici.Kutu.TextChanged += (_, _) => Filtrele();
        SecimGuncelle();
    }

    public async Task YenileAsync() => await YukleAsync();

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        await YukleAsync();
    }

    private async Task YukleAsync()
    {
        var liste = await _servis.ListeleAsync();
        if (IsDisposed) return;
        _tum = liste;
        Filtrele();
    }

    private void Filtrele()
    {
        var kelimeler = AramaYardimcisi.KelimelereBol(araKullanici.Kutu.Text);
        var liste = kelimeler.Length == 0
            ? _tum
            : _tum.Where(k => AramaYardimcisi.TumKelimelerEslesiyor(
                kelimeler, k.KullaniciAdi, k.AdSoyad, k.RolMetni)).ToList();

        gridKullanicilar.DataSource = liste;
        lblSayi.Text = $"{liste.Count} kullanıcı listeleniyor";
        SecimGuncelle();
    }

    private Kullanici? Secili() => gridKullanicilar.CurrentRow?.DataBoundItem as Kullanici;

    private void SecimGuncelle()
    {
        var satir = Secili();
        btnDuzenle.Enabled = satir != null;
        btnSil.Enabled = satir != null && satir.Id != _islemYapanId;
    }

    private async Task YeniAsync()
    {
        using var f = new KullaniciFormu(null, _islemYapanId);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task DuzenleAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        var kullanici = await _servis.GetirAsync(satir.Id);
        if (kullanici == null) return;

        using var f = new KullaniciFormu(kullanici, _islemYapanId);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task SilAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        var cevap = MessageBox.Show(FindForm(),
            $"'{satir.KullaniciAdi}' kullanıcısı kalıcı olarak silinecek. Devam edilsin mi?",
            "Kullanıcıyı Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes) return;

        var sonuc = await _servis.SilAsync(satir.Id, _islemYapanId);
        MessageBox.Show(FindForm(), sonuc.Mesaj, sonuc.Basarili ? "Kullanıcı Silindi" : "İşlem tamamlanamadı",
            MessageBoxButtons.OK, sonuc.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        await YukleAsync();
    }
}
