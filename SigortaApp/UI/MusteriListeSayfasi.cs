using System.ComponentModel;
using SigortaApp.Forms;
using SigortaApp.Models;
using SigortaApp.Services;

namespace SigortaApp.UI;

public partial class MusteriListeSayfasi : UserControl, IYenilenebilirSayfa
{
    private readonly MusteriService _servis = new();
    private CancellationTokenSource? _aramaCts;
    private int _yuklemeSurum;

    public MusteriListeSayfasi()
    {
        InitializeComponent();

        Tema.GridUygula(gridMusteriler);
        colAdSoyad.DefaultCellStyle.Font = Tema.Kalin;
        colDogum.DefaultCellStyle.Format = "dd.MM.yyyy";
        colKayit.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

        btnYeni.Click += async (_, _) => await YeniAsync();
        btnDuzenle.Click += async (_, _) => await DuzenleAsync();
        btnGecmis.Click += (_, _) => GecmisAc();
        btnSaglik.Click += (_, _) => SaglikBeyaniAc();
        btnSil.Click += async (_, _) => await SilAsync();
        gridMusteriler.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await DuzenleAsync();
        };
        gridMusteriler.SelectionChanged += (_, _) => SecimGuncelle();
        araMusteri.Kutu.TextChanged += AramaDegisti;
        SecimGuncelle();
    }

    public async Task YenileAsync() => await YukleAsync();

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        await YukleAsync();
    }

    private async void AramaDegisti(object? sender, EventArgs e)
    {
        _aramaCts?.Cancel();
        _aramaCts?.Dispose();
        _aramaCts = new CancellationTokenSource();
        var token = _aramaCts.Token;
        try
        {
            await Task.Delay(300, token);
            if (!IsDisposed) await YukleAsync();
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Task YukleAsync()
    {
        int surum = ++_yuklemeSurum;
        var liste = await _servis.AraAsync(araMusteri.Kutu.Text);
        if (IsDisposed || surum != _yuklemeSurum) return;
        gridMusteriler.DataSource = liste;
        lblSayi.Text = $"{liste.Count} müşteri listeleniyor";
        SecimGuncelle();
    }

    private Musteri? Secili() => gridMusteriler.CurrentRow?.DataBoundItem as Musteri;

    private void SecimGuncelle()
    {
        var secili = Secili() != null;
        btnDuzenle.Enabled = secili;
        btnGecmis.Enabled = secili;
        btnSaglik.Enabled = secili;
        btnSil.Enabled = secili;
    }

    private async Task YeniAsync()
    {
        using var f = new MusteriFormu();
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task DuzenleAsync()
    {
        var m = Secili();
        if (m == null) return;

        using var f = new MusteriFormu(m);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private void GecmisAc()
    {
        var m = Secili();
        if (m == null) return;

        using var f = new MusteriGecmisiPenceresi(m.Id);
        f.ShowDialog(FindForm());
    }

    private void SaglikBeyaniAc()
    {
        var m = Secili();
        if (m == null) return;

        using var f = new SaglikBeyaniFormu(m.Id, m.AdSoyad);
        f.ShowDialog(FindForm());
    }

    private async Task SilAsync()
    {
        var m = Secili();
        if (m == null) return;

        var onay = MessageBox.Show(FindForm(),
            $"{m.AdSoyad} adlı müşteri silinecek. Emin misiniz?\n(Geçmiş poliçe ve hasar kayıtları korunur.)",
            "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (onay != DialogResult.Yes) return;

        var sonuc = await _servis.SilAsync(m.Id);
        if (!sonuc.Basarili)
            MessageBox.Show(FindForm(), sonuc.Mesaj, "Müşteri Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        await YukleAsync();
    }
}
