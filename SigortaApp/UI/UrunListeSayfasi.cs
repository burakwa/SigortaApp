using System.ComponentModel;
using SigortaApp.Forms;
using SigortaApp.Models;
using SigortaApp.Services;

namespace SigortaApp.UI;

public partial class UrunListeSayfasi : UserControl, IYenilenebilirSayfa
{
    private readonly UrunService _servis = new();
    private CancellationTokenSource? _aramaCts;
    private int _yuklemeSurum;

    public UrunListeSayfasi()
    {
        InitializeComponent();

        Tema.GridUygula(gridUrunler);
        Tema.SagaHizala(colTeminatSayisi);
        colAd.DefaultCellStyle.Font = Tema.Kalin;

        gridUrunler.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || gridUrunler.Columns[e.ColumnIndex].DataPropertyName != "Durum") return;
            e.CellStyle.Font = Tema.Kalin;
            e.CellStyle.ForeColor = (e.Value as string) == "Aktif" ? Tema.Basari : Tema.MetinSoluk;
        };

        btnYeni.Click += async (_, _) => await YeniAsync();
        btnDuzenle.Click += async (_, _) => await DuzenleAsync();
        btnTeminat.Click += async (_, _) => await TeminatlariAcAsync();
        btnDurum.Click += async (_, _) => await DurumDegistirAsync();
        gridUrunler.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await TeminatlariAcAsync();
        };
        gridUrunler.SelectionChanged += (_, _) => SecimGuncelle();
        araUrun.Kutu.TextChanged += AramaDegisti;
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
        var liste = await _servis.AraAsync(araUrun.Kutu.Text);
        if (IsDisposed || surum != _yuklemeSurum) return;
        gridUrunler.DataSource = liste;
        lblSayi.Text = $"{liste.Count} ürün listeleniyor";
        SecimGuncelle();
    }

    private UrunSatiri? Secili() => gridUrunler.CurrentRow?.DataBoundItem as UrunSatiri;

    private void SecimGuncelle()
    {
        var secili = Secili() != null;
        btnDuzenle.Enabled = secili;
        btnTeminat.Enabled = secili;
        btnDurum.Enabled = secili;
    }

    private async Task YeniAsync()
    {
        using var f = new UrunFormu();
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task DuzenleAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        var urun = await _servis.GetirAsync(satir.Id);
        if (urun == null) return;

        using var f = new UrunFormu(urun);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task TeminatlariAcAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        using var f = new UrunTeminatlariPenceresi(satir.Id, satir.Ad);
        f.ShowDialog(FindForm());
        await YukleAsync();
    }

    private async Task DurumDegistirAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        var sonuc = await _servis.DurumDegistirAsync(satir.Id);
        if (!sonuc.Basarili)
            MessageBox.Show(FindForm(), sonuc.Mesaj, "Ürün", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        await YukleAsync();
    }
}
