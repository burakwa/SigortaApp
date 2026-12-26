using System.ComponentModel;
using System.Globalization;
using System.Text;
using SigortaApp.Models;
using SigortaApp.Services;

namespace SigortaApp.UI;

public partial class RaporlarSayfasi : UserControl, IYenilenebilirSayfa
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly RaporService _servis = new();
    private List<UrunRaporSatiri> _satirlar = new();
    private int _yuklemeSurum;

    public RaporlarSayfasi()
    {
        InitializeComponent();

        Tema.GridUygula(gridUrun);
        Tema.SagaHizala(colPolice, colAktif, colPrim, colTahsilat, colHasar, colOran);
        colKod.DefaultCellStyle.Font = Tema.Kalin;
        colUrun.DefaultCellStyle.Font = Tema.Kalin;
        colPrim.DefaultCellStyle.Format = "N2";
        colTahsilat.DefaultCellStyle.Format = "N2";
        colHasar.DefaultCellStyle.Format = "N2";
        colOran.DefaultCellStyle.Font = Tema.Kalin;

        gridUrun.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || gridUrun.Columns[e.ColumnIndex].DataPropertyName != "HasarPrimOraniMetni") return;
            if (gridUrun.Rows[e.RowIndex].DataBoundItem is not UrunRaporSatiri satir) return;

            e.CellStyle.ForeColor = satir.Prim <= 0
                ? Tema.MetinSoluk
                : satir.HasarPrimOrani >= 100m ? Tema.Tehlike
                : satir.HasarPrimOrani >= 60m ? Tema.Uyari
                : Tema.Basari;
        };

        btnYenile.Click += async (_, _) => await YukleAsync();
        btnCsv.Click += (_, _) => CsvAktar();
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
        int surum = ++_yuklemeSurum;
        var ozet = await _servis.OzetGetirAsync();
        var satirlar = await _servis.UrunRaporuAsync();
        if (IsDisposed || surum != _yuklemeSurum) return;

        _satirlar = satirlar;

        kartPrim.Deger = $"{ozet.ToplamPrim:N2} ₺";
        kartPrim.Alt = $"{ozet.AktifPolice} aktif poliçe  ·  {ozet.TeklifSayisi} teklif";

        kartTahsilat.Deger = $"{ozet.TahsilEdilen:N2} ₺";
        kartTahsilat.Alt = $"Bekleyen {ozet.BekleyenTahsilat:N2} ₺"
                           + (ozet.GecikmisTaksit > 0 ? $"  ·  {ozet.GecikmisTaksit} gecikmiş taksit" : "");

        kartHasar.Deger = $"{ozet.ToplamHasar:N2} ₺";
        kartHasar.Alt = $"Ödenen {ozet.OdenenHasar:N2} ₺  ·  {ozet.HasarSayisi} hasar ({ozet.AcikHasarSayisi} açık)";

        kartOran.Deger = $"%{ozet.HasarPrimOrani:0.0}";
        kartOran.Alt = "hasar / prim oranı";

        gridUrun.DataSource = satirlar;
        lblBilgi.Text = $"{satirlar.Count} ürün  ·  {ozet.MusteriSayisi} müşteri  ·  {ozet.ToplamPolice} poliçe kaydı";
    }

    private void CsvAktar()
    {
        if (_satirlar.Count == 0)
        {
            MessageBox.Show(this, "Dışa aktarılacak rapor verisi yok.", "CSV Dışa Aktar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Title = "Ürün Raporunu Dışa Aktar",
            Filter = "CSV Dosyası (*.csv)|*.csv",
            FileName = $"sigorta-urun-raporu-{DateTime.Today:yyyyMMdd}.csv"
        };
        if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

        try
        {
            var sb = new StringBuilder();
            sb.AppendLine("Ürün Kodu;Ürün Adı;Ürün Türü;Poliçe;Aktif Poliçe;Prim (TL);Tahsilat (TL);Hasar (TL);Hasar Sayısı;Hasar/Prim Oranı");
            foreach (var s in _satirlar)
            {
                sb.AppendLine(string.Join(";",
                    Csv(s.UrunKodu),
                    Csv(s.UrunAdi),
                    Csv(s.UrunTuru),
                    s.PoliceSayisi.ToString(Tr),
                    s.AktifPolice.ToString(Tr),
                    s.Prim.ToString("N2", Tr),
                    s.Tahsilat.ToString("N2", Tr),
                    s.Hasar.ToString("N2", Tr),
                    s.HasarSayisi.ToString(Tr),
                    Csv(s.HasarPrimOraniMetni)));
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
            MessageBox.Show(this, $"Rapor dışa aktarıldı:\n{sfd.FileName}", "CSV Dışa Aktar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Dosya yazılamadı: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string Csv(string? deger)
    {
        string s = deger ?? "";
        return s.Contains(';') || s.Contains('"') || s.Contains('\n') || s.Contains('\r')
            ? "\"" + s.Replace("\"", "\"\"") + "\""
            : s;
    }
}
