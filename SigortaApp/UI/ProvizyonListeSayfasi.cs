using System.ComponentModel;
using SigortaApp.Forms;
using SigortaApp.Models;
using SigortaApp.Services;

namespace SigortaApp.UI;

public partial class ProvizyonListeSayfasi : UserControl, IYenilenebilirSayfa
{
    private readonly ProvizyonService _servis = new();
    private CancellationTokenSource? _aramaCts;
    private int _yuklemeSurum;

    public ProvizyonListeSayfasi()
    {
        InitializeComponent();

        Tema.FormUygula(this);
        Tema.GridUygula(gridProvizyonlar);
        Tema.SagaHizala(colTahmini, colOnaylanan);
        colProvizyonNo.DefaultCellStyle.Font = Tema.Kalin;
        colTalep.DefaultCellStyle.Format = "dd.MM.yyyy";
        colTahmini.DefaultCellStyle.Format = "N2";
        colOnaylanan.DefaultCellStyle.Format = "N2";
        cmbDurum.SelectedIndex = 0;

        gridProvizyonlar.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || gridProvizyonlar.Columns[e.ColumnIndex].DataPropertyName != "Durum") return;
            e.CellStyle.Font = Tema.Kalin;
            e.CellStyle.ForeColor = Tema.ProvizyonDurumRengi(e.Value as string ?? "");
        };

        btnYeni.Click += async (_, _) => await YeniAsync();
        btnDuzenle.Click += async (_, _) => await DuzenleAsync();
        btnSil.Click += async (_, _) => await SilAsync();
        gridProvizyonlar.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await DuzenleAsync();
        };
        gridProvizyonlar.SelectionChanged += (_, _) => SecimGuncelle();
        araProvizyon.Kutu.TextChanged += AramaDegisti;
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
        var liste = await _servis.AraAsync(araProvizyon.Kutu.Text, durum);
        if (IsDisposed || surum != _yuklemeSurum) return;
        gridProvizyonlar.DataSource = liste;
        lblSayi.Text = $"{liste.Count} provizyon kaydı listeleniyor";
        SecimGuncelle();
    }

    private ProvizyonSatiri? Secili() => gridProvizyonlar.CurrentRow?.DataBoundItem as ProvizyonSatiri;

    private void SecimGuncelle()
    {
        var satir = Secili();
        bool bekliyor = satir != null && satir.DurumKodu == ProvizyonDurumu.Beklemede;
        btnDuzenle.Enabled = bekliyor;
        btnSil.Enabled = bekliyor;
    }

    private async Task YeniAsync()
    {
        using var f = new ProvizyonFormu();
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task DuzenleAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        if (satir.DurumKodu != ProvizyonDurumu.Beklemede)
        {
            MessageBox.Show(FindForm(), "Sonuçlanmış provizyon kaydı düzenlenemez.", "Provizyon",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var provizyon = await _servis.GetirAsync(satir.Id);
        if (provizyon == null) return;

        using var f = new ProvizyonFormu(provizyon, $"{satir.PoliceNo}  ·  {satir.MusteriAdSoyad}");
        if (f.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
    }

    private async Task SilAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        if (satir.DurumKodu != ProvizyonDurumu.Beklemede)
        {
            MessageBox.Show(FindForm(), "Yalnızca beklemede olan provizyon kayıtları silinebilir.", "Provizyon",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var onay = MessageBox.Show(FindForm(),
            $"{satir.ProvizyonNo} numaralı provizyon kaydı silinecek. Emin misiniz?",
            "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (onay != DialogResult.Yes) return;

        var sonuc = await _servis.SilAsync(satir.Id);
        if (!sonuc.Basarili)
            MessageBox.Show(FindForm(), sonuc.Mesaj, "Provizyon Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        await YukleAsync();
    }
}
