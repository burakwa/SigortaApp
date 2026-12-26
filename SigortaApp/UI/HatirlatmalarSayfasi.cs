using System.ComponentModel;
using SigortaApp.Forms;
using SigortaApp.Models;
using SigortaApp.Services;

namespace SigortaApp.UI;

public partial class HatirlatmalarSayfasi : UserControl, IYenilenebilirSayfa
{
    private readonly HatirlatmaService _servis = new();
    private CancellationTokenSource? _aramaCts;
    private int _yuklemeSurum;

    public HatirlatmalarSayfasi()
    {
        InitializeComponent();

        Tema.FormUygula(this);
        Tema.GridUygula(gridHatirlatmalar);
        colBaslik.DefaultCellStyle.Font = Tema.Kalin;
        colTarih.DefaultCellStyle.Format = "dd.MM.yyyy";
        cmbTur.SelectedIndex = 0;

        gridHatirlatmalar.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || gridHatirlatmalar.Columns[e.ColumnIndex].DataPropertyName != "KalanGunMetni") return;
            if (gridHatirlatmalar.Rows[e.RowIndex].DataBoundItem is not HatirlatmaSatiri satir) return;

            e.CellStyle.Font = Tema.Kalin;
            e.CellStyle.ForeColor = satir.KalanGun < 0 ? Tema.Tehlike
                : satir.KalanGun <= 7 ? Tema.Uyari
                : Tema.MetinSoluk;
        };

        btnYenile.Click += async (_, _) => await YukleAsync();
        btnPoliceAc.Click += async (_, _) => await PoliceAcAsync();
        gridHatirlatmalar.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await PoliceAcAsync();
        };
        gridHatirlatmalar.SelectionChanged += (_, _) => SecimGuncelle();
        araHatirlatma.Kutu.TextChanged += AramaDegisti;
        cmbTur.SelectedIndexChanged += async (_, _) =>
        {
            if (cmbTur.SelectedIndex >= 0) await YukleAsync();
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
        var tur = cmbTur.SelectedItem as string ?? "Tümü";
        var liste = await _servis.AraAsync(araHatirlatma.Kutu.Text, tur);
        if (IsDisposed || surum != _yuklemeSurum) return;
        gridHatirlatmalar.DataSource = liste;
        int gecikmis = liste.Count(s => s.KalanGun < 0);
        lblSayi.Text = $"{liste.Count} hatırlatma · {gecikmis} gecikmiş";
        SecimGuncelle();
    }

    private HatirlatmaSatiri? Secili() => gridHatirlatmalar.CurrentRow?.DataBoundItem as HatirlatmaSatiri;

    private void SecimGuncelle()
    {
        btnPoliceAc.Enabled = Secili() != null;
    }

    private async Task PoliceAcAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        using var f = new PoliceDetayPenceresi(satir.PoliceId);
        f.ShowDialog(FindForm());
        await YukleAsync();
    }
}
