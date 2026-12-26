using System.ComponentModel;
using SigortaApp.Forms;
using SigortaApp.Models;
using SigortaApp.Services;

namespace SigortaApp.UI;

public partial class HasarListeSayfasi : UserControl, IYenilenebilirSayfa
{
    private readonly HasarService _servis = new();
    private CancellationTokenSource? _aramaCts;
    private int _yuklemeSurum;

    public HasarListeSayfasi()
    {
        InitializeComponent();

        Tema.FormUygula(this);
        Tema.GridUygula(gridHasarlar);
        Tema.SagaHizala(colTutar);
        colTarih.DefaultCellStyle.Format = "dd.MM.yyyy";
        colPoliceNo.DefaultCellStyle.Font = Tema.Kalin;
        colTutar.DefaultCellStyle.Format = "N2";
        cmbDurum.SelectedIndex = 0;

        gridHasarlar.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || gridHasarlar.Columns[e.ColumnIndex].DataPropertyName != "Durum") return;
            e.CellStyle.Font = Tema.Kalin;
            e.CellStyle.ForeColor = Tema.HasarDurumRengi(e.Value as string ?? "");
        };

        btnYeni.Click += async (_, _) => await YeniAsync();
        btnDuzenle.Click += async (_, _) => await DuzenleAsync();
        gridHasarlar.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await DuzenleAsync();
        };
        gridHasarlar.SelectionChanged += (_, _) => SecimGuncelle();
        araHasar.Kutu.TextChanged += AramaDegisti;
        cmbDurum.SelectedIndexChanged += async (_, _) =>
        {
            if (cmbDurum.SelectedIndex >= 0) await YukleAsync();
        };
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
        var durum = cmbDurum.SelectedItem as string ?? "Tümü";
        var liste = await _servis.AraAsync(araHasar.Kutu.Text, durum);
        if (IsDisposed || surum != _yuklemeSurum) return;
        gridHasarlar.DataSource = liste;
        lblSayi.Text = $"{liste.Count} hasar kaydı listeleniyor";
        SecimGuncelle();
    }

    private HasarSatiri? Secili() => gridHasarlar.CurrentRow?.DataBoundItem as HasarSatiri;

    private void SecimGuncelle()
    {
        var satir = Secili();
        btnDuzenle.Enabled = satir != null && satir.DurumKodu != HasarDurumu.Odendi;
    }

    private async Task YeniAsync()
    {
        using var f = new HasarFormu();
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task DuzenleAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        if (satir.DurumKodu == HasarDurumu.Odendi)
        {
            MessageBox.Show(FindForm(), "Ödenmiş hasar kaydı değiştirilemez.", "Hasar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var hasar = await _servis.GetirAsync(satir.Id);
        if (hasar == null) return;

        using var f = new HasarFormu(hasar, $"{satir.PoliceNo}  ·  {satir.MusteriAdSoyad}");
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }
}
