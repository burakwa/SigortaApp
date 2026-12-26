using System.ComponentModel;
using SigortaApp.Forms;
using SigortaApp.Models;
using SigortaApp.Services;

namespace SigortaApp.UI;

public partial class PoliceListeSayfasi : UserControl, IYenilenebilirSayfa
{
    private readonly PoliceService _servis = new();
    private CancellationTokenSource? _aramaCts;
    private int _yuklemeSurum;

    public PoliceListeSayfasi()
    {
        InitializeComponent();

        Tema.FormUygula(this);
        Tema.GridUygula(gridPoliceler);
        Tema.SagaHizala(colPrim);
        colPoliceNo.DefaultCellStyle.Font = Tema.Kalin;
        colBaslangic.DefaultCellStyle.Format = "dd.MM.yyyy";
        colBitis.DefaultCellStyle.Format = "dd.MM.yyyy";
        colPrim.DefaultCellStyle.Format = "N2";
        cmbDurum.SelectedIndex = 0;

        gridPoliceler.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || gridPoliceler.Columns[e.ColumnIndex].DataPropertyName != "Durum") return;
            e.CellStyle.Font = Tema.Kalin;
            e.CellStyle.ForeColor = Tema.PoliceDurumRengi(e.Value as string ?? "");
        };

        btnYeni.Click += async (_, _) => await YeniAsync();
        btnDetay.Click += async (_, _) => await DetayAcAsync();
        btnDuzenle.Click += async (_, _) => await DuzenleAsync();
        btnIptalEt.Click += async (_, _) => await IptalEtAsync();
        gridPoliceler.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await DetayAcAsync();
        };
        gridPoliceler.SelectionChanged += (_, _) => SecimGuncelle();
        araPolice.Kutu.TextChanged += AramaDegisti;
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
        var liste = await _servis.AraAsync(araPolice.Kutu.Text, durum);
        if (IsDisposed || surum != _yuklemeSurum) return;
        gridPoliceler.DataSource = liste;
        lblSayi.Text = $"{liste.Count} poliçe listeleniyor";
        SecimGuncelle();
    }

    private PoliceSatiri? Secili() => gridPoliceler.CurrentRow?.DataBoundItem as PoliceSatiri;

    private void SecimGuncelle()
    {
        var satir = Secili();
        btnDetay.Enabled = satir != null;
        btnDuzenle.Enabled = satir != null
                          && (satir.HamDurum == PoliceDurumu.Bagli || satir.HamDurum == PoliceDurumu.Teklif);
        btnIptalEt.Enabled = satir != null && satir.HamDurum == PoliceDurumu.Bagli && satir.Durum == "Aktif";
    }

    private async Task YeniAsync()
    {
        using var f = new PoliceFormu();
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task DetayAcAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        using var f = new PoliceDetayPenceresi(satir.Id);
        f.ShowDialog(FindForm());
        await YukleAsync();
    }

    private async Task DuzenleAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        var police = await _servis.GetirAsync(satir.Id);
        if (police == null) return;

        using var f = new PoliceFormu(police);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task IptalEtAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        using var f = new IptalFormu(satir.Id);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }
}
