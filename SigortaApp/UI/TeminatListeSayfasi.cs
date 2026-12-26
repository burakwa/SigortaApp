using System.ComponentModel;
using SigortaApp.Forms;
using SigortaApp.Models;
using SigortaApp.Services;

namespace SigortaApp.UI;

public partial class TeminatListeSayfasi : UserControl, IYenilenebilirSayfa
{
    private readonly TeminatService _servis = new();
    private CancellationTokenSource? _aramaCts;
    private int _yuklemeSurum;

    public TeminatListeSayfasi()
    {
        InitializeComponent();

        Tema.GridUygula(gridTeminatlar);
        colAd.DefaultCellStyle.Font = Tema.Kalin;

        btnYeni.Click += async (_, _) => await YeniAsync();
        btnDuzenle.Click += async (_, _) => await DuzenleAsync();
        btnSil.Click += async (_, _) => await SilAsync();
        gridTeminatlar.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await DuzenleAsync();
        };
        gridTeminatlar.SelectionChanged += (_, _) => SecimGuncelle();
        araTeminat.Kutu.TextChanged += AramaDegisti;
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
        var liste = await _servis.AraAsync(araTeminat.Kutu.Text);
        if (IsDisposed || surum != _yuklemeSurum) return;
        gridTeminatlar.DataSource = liste;
        lblSayi.Text = $"{liste.Count} teminat listeleniyor";
        SecimGuncelle();
    }

    private Teminat? Secili() => gridTeminatlar.CurrentRow?.DataBoundItem as Teminat;

    private void SecimGuncelle()
    {
        var secili = Secili() != null;
        btnDuzenle.Enabled = secili;
        btnSil.Enabled = secili;
    }

    private async Task YeniAsync()
    {
        using var f = new TeminatFormu();
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task DuzenleAsync()
    {
        var t = Secili();
        if (t == null) return;

        using var f = new TeminatFormu(t);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task SilAsync()
    {
        var t = Secili();
        if (t == null) return;

        var onay = MessageBox.Show(FindForm(),
            $"{t.Ad} teminatı silinecek. Emin misiniz?",
            "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (onay != DialogResult.Yes) return;

        var sonuc = await _servis.SilAsync(t.Id);
        if (!sonuc.Basarili)
            MessageBox.Show(FindForm(), sonuc.Mesaj, "Teminat Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        await YukleAsync();
    }
}
