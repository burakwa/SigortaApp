using System.ComponentModel;
using System.Globalization;
using SigortaApp.Forms;
using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.UI;

public partial class AnaSayfa : UserControl, IYenilenebilirSayfa
{
    private readonly DashboardService _servis = new();
    private bool _yukleniyor;

    public AnaSayfa()
    {
        InitializeComponent();

        Tema.GridUygula(gridYenilemeler);
        Tema.GridUygula(gridHasarlar);
        Tema.SagaHizala(colPrim, colHasarTutar);
        colPoliceNo.DefaultCellStyle.Font = Tema.Kalin;
        colKalan.DefaultCellStyle.Font = Tema.Kalin;
        colHasarPoliceNo.DefaultCellStyle.Font = Tema.Kalin;
        colHasarDurum.DefaultCellStyle.Font = Tema.Kalin;

        gridYenilemeler.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (gridYenilemeler.Columns[e.ColumnIndex].DataPropertyName != "Kalan") return;
            if (gridYenilemeler.Rows[e.RowIndex].DataBoundItem is not YenilemeSatiri satir) return;

            e.CellStyle.Font = Tema.Kalin;
            e.CellStyle.ForeColor = satir.KalanGun < 0 ? Tema.Tehlike
                                  : satir.KalanGun <= 7 ? Tema.Uyari
                                  : Tema.Metin;
        };

        gridHasarlar.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (gridHasarlar.Columns[e.ColumnIndex].DataPropertyName != "Durum") return;
            e.CellStyle.ForeColor = Tema.HasarDurumRengi(e.Value?.ToString() ?? "");
        };

        gridYenilemeler.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex < 0) return;
            if (gridYenilemeler.Rows[e.RowIndex].DataBoundItem is not YenilemeSatiri satir) return;
            await DetayAcAsync(satir.PoliceId);
        };

        gridHasarlar.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex < 0) return;
            if (gridHasarlar.Rows[e.RowIndex].DataBoundItem is not SonHasarSatiri satir) return;
            await DetayAcAsync(satir.PoliceId);
        };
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
        if (_yukleniyor) return;
        _yukleniyor = true;
        try
        {
            lblAlt.Text = DateTime.Today.ToString("d MMMM yyyy, dddd", new CultureInfo("tr-TR"));
            var o = await _servis.GetirAsync();
            if (IsDisposed) return;

            kartMusteri.Deger = o.ToplamMusteri.ToString("N0");
            kartMusteri.Alt = "kayıtlı müşteri";

            kartPolice.Deger = o.BagliPolice.ToString("N0");
            kartPolice.Alt = o.TeklifSayisi > 0 ? $"{o.TeklifSayisi} teklif bekliyor" : "bağlı, vadesi gelmemiş";

            kartHasar.Deger = o.BekleyenHasar.ToString("N0");
            kartHasar.Alt = "onay bekliyor";

            kartYenileme.Deger = o.YaklasanYenileme.ToString("N0");
            kartYenileme.Alt = o.VadesiGecen > 0
                ? $"{o.VadesiGecen} poliçenin vadesi geçmiş"
                : "vadesi geçmiş poliçe yok";

            gridYenilemeler.DataSource = o.Yenilemeler;
            gridHasarlar.DataSource = o.SonHasarlar;
            gridYenilemeler.ClearSelection();
            gridHasarlar.ClearSelection();

            lblBilgi.ForeColor = Tema.MetinSoluk;
            lblBilgi.Text = o.Yenilemeler.Count == 0
                ? $"{o.HatirlatmaGunu} gün içinde biten ya da vadesi geçmiş poliçe yok"
                : $"Önümüzdeki {o.HatirlatmaGunu} gün içinde biten ve vadesi geçmiş poliçeler listeleniyor";
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                lblBilgi.ForeColor = Tema.Tehlike;
                lblBilgi.Text = "Veriler yüklenemedi: " + ex.Message;
            }
        }
        finally
        {
            _yukleniyor = false;
        }
    }

    private async Task DetayAcAsync(int policeId)
    {
        using var pencere = new PoliceDetayPenceresi(policeId);
        pencere.ShowDialog(FindForm());
        if (!IsDisposed) await YukleAsync();
    }
}
