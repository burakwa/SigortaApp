using System.ComponentModel;
using SigortaApp.Forms;
using SigortaApp.Models;
using SigortaApp.Services;

namespace SigortaApp.UI;

public partial class KurumListeSayfasi : UserControl, IYenilenebilirSayfa
{
    private readonly KurumService _servis = new();
    private CancellationTokenSource? _aramaCts;
    private int _yuklemeSurum;

    public KurumListeSayfasi()
    {
        InitializeComponent();

        Tema.FormUygula(this);
        Tema.GridUygula(gridKurumlar);
        Tema.SagaHizala(colIndirim);
        colKurum.DefaultCellStyle.Font = Tema.Kalin;
        colBitis.DefaultCellStyle.Format = "dd.MM.yyyy";
        cmbTur.SelectedIndex = 0;

        gridKurumlar.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || gridKurumlar.Columns[e.ColumnIndex].DataPropertyName != "Durum") return;
            e.CellStyle.Font = Tema.Kalin;
            e.CellStyle.ForeColor = Tema.KurumDurumRengi(e.Value as string ?? "");
        };

        btnYeni.Click += async (_, _) => await YeniAsync();
        btnDuzenle.Click += async (_, _) => await DuzenleAsync();
        btnSil.Click += async (_, _) => await SilAsync();
        gridKurumlar.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await DuzenleAsync();
        };
        gridKurumlar.SelectionChanged += (_, _) => SecimGuncelle();
        araKurum.Kutu.TextChanged += AramaDegisti;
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
        var liste = await _servis.AraAsync(araKurum.Kutu.Text, tur);
        if (IsDisposed || surum != _yuklemeSurum) return;
        gridKurumlar.DataSource = liste;
        lblSayi.Text = $"{liste.Count} kurum listeleniyor";
        SecimGuncelle();
    }

    private KurumSatiri? Secili() => gridKurumlar.CurrentRow?.DataBoundItem as KurumSatiri;

    private void SecimGuncelle()
    {
        var secili = Secili() != null;
        btnDuzenle.Enabled = secili;
        btnSil.Enabled = secili;
    }

    private async Task YeniAsync()
    {
        using var f = new KurumFormu();
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task DuzenleAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        var kurum = await _servis.GetirAsync(satir.Id);
        if (kurum == null) return;

        using var f = new KurumFormu(kurum);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task SilAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        var onay = MessageBox.Show(FindForm(),
            $"{satir.Ad} adlı kurum silinecek. Emin misiniz?",
            "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (onay != DialogResult.Yes) return;

        var sonuc = await _servis.SilAsync(satir.Id);
        if (!sonuc.Basarili)
            MessageBox.Show(FindForm(), sonuc.Mesaj, "Kurum Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        await YukleAsync();
    }
}
