using System.ComponentModel;
using SigortaApp.Forms;
using SigortaApp.Models;
using SigortaApp.Services;

namespace SigortaApp.UI;

public partial class TanimlarSayfasi : UserControl, IYenilenebilirSayfa
{
    private readonly TarifeService _servis = new();
    private int _sira;

    public TanimlarSayfasi()
    {
        InitializeComponent();
        Tema.GridUygula(gridTanimlar);

        gridTanimlar.CellFormatting += GridTanimlar_CellFormatting;
        gridTanimlar.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await DuzenleAsync();
        };
        gridTanimlar.SelectionChanged += (_, _) => SecimGuncelle();

        btnTarifeler.Click += async (_, _) => await SekmeDegistirAsync(0);
        btnVergiler.Click += async (_, _) => await SekmeDegistirAsync(1);
        btnKisaDonem.Click += async (_, _) => await SekmeDegistirAsync(2);
        btnYeni.Click += async (_, _) => await YeniAsync();
        btnDuzenle.Click += async (_, _) => await DuzenleAsync();
        btnSil.Click += async (_, _) => await SilAsync();

        SekmeStillleri();
        SecimGuncelle();
    }

    public async Task YenileAsync() => await YukleAsync();

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        await YukleAsync();
    }

    private static string Aciklama(int sira) => sira switch
    {
        0 => "Ürün, tarife grubu ve yaş aralığına göre yıllık net prim listesi. Poliçe prim hesabında kullanılır.",
        1 => "Net prim üzerine yüzde olarak eklenen vergi ve katkı kalemleri. Kapsam tüm ürünler veya tek ürün olabilir.",
        _ => "İptalde kısa dönem tarifesi seçildiğinde geçen güne göre kazanılan prim oranı."
    };

    private void SekmeStillleri()
    {
        btnTarifeler.Stil = _sira == 0 ? ButonStili.Birincil : ButonStili.Ikincil;
        btnVergiler.Stil = _sira == 1 ? ButonStili.Birincil : ButonStili.Ikincil;
        btnKisaDonem.Stil = _sira == 2 ? ButonStili.Birincil : ButonStili.Ikincil;
        lblSekmeAciklama.Text = Aciklama(_sira);
    }

    private async Task SekmeDegistirAsync(int sira)
    {
        _sira = sira;
        SekmeStillleri();
        await YukleAsync();
    }

    private async Task YukleAsync()
    {
        int sira = _sira;
        lblSayi.ForeColor = Tema.MetinSoluk;
        lblSayi.Text = "Yükleniyor...";
        gridTanimlar.Enabled = false;

        try
        {
            switch (sira)
            {
                case 0:
                {
                    var liste = await _servis.TarifeListeleAsync();
                    if (IsDisposed || _sira != sira) return;
                    KolonlariKur(sira);
                    gridTanimlar.DataSource = liste;
                    lblSayi.Text = $"{liste.Count} tarife satırı  ·  Çift tıklayarak düzenleyebilirsiniz";
                    break;
                }
                case 1:
                {
                    var liste = await _servis.VergiListeleAsync();
                    if (IsDisposed || _sira != sira) return;
                    KolonlariKur(sira);
                    gridTanimlar.DataSource = liste;
                    lblSayi.Text = $"{liste.Count} vergi tanımı  ·  Çift tıklayarak düzenleyebilirsiniz";
                    break;
                }
                default:
                {
                    var liste = await _servis.KisaDonemListeleAsync();
                    if (IsDisposed || _sira != sira) return;
                    KolonlariKur(sira);
                    gridTanimlar.DataSource = liste;
                    lblSayi.Text = $"{liste.Count} kısa dönem oranı  ·  Çift tıklayarak düzenleyebilirsiniz";
                    break;
                }
            }

            gridTanimlar.ClearSelection();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                lblSayi.ForeColor = Tema.Tehlike;
                lblSayi.Text = "Yüklenemedi: " + ex.Message;
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                gridTanimlar.Enabled = true;
                SecimGuncelle();
            }
        }
    }

    private void KolonlariKur(int sira)
    {
        gridTanimlar.DataSource = null;
        gridTanimlar.Columns.Clear();

        switch (sira)
        {
            case 0:
                EkleKolon("UrunAdi", "ÜRÜN", 30, true);
                EkleKolon("Grup", "GRUP", 12);
                EkleKolon("YasAraligi", "YAŞ ARALIĞI", 14);
                EkleKolon("YillikPrim", "YILLIK PRİM (₺)", 18, false, "N2", true);
                EkleKolon("Gecerlilik", "GEÇERLİLİK", 26);
                break;
            case 1:
                EkleKolon("Ad", "VERGİ ADI", 30, true);
                EkleKolon("Oran", "ORAN (%)", 12, false, "0.##", true);
                EkleKolon("Kapsam", "KAPSAM", 36);
                EkleKolon("Durum", "DURUM", 14, true);
                break;
            default:
                EkleKolon("MaxGun", "MAKSİMUM GÜN", 45, false, "N0");
                EkleKolon("PrimOrani", "KAZANILAN PRİM ORANI (%)", 55, false, "0.##", true);
                break;
        }
    }

    private void EkleKolon(string ozellik, string baslik, float agirlik, bool kalin = false, string? bicim = null, bool sagaHizala = false)
    {
        var kolon = new DataGridViewTextBoxColumn
        {
            Name = "col" + ozellik,
            DataPropertyName = ozellik,
            HeaderText = baslik,
            FillWeight = agirlik,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (kalin) kolon.DefaultCellStyle.Font = Tema.Kalin;
        if (bicim != null) kolon.DefaultCellStyle.Format = bicim;
        if (sagaHizala) Tema.SagaHizala(kolon);
        gridTanimlar.Columns.Add(kolon);
    }

    private void GridTanimlar_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (_sira != 1) return;

        string ozellik = gridTanimlar.Columns[e.ColumnIndex].DataPropertyName;
        if (ozellik != "Durum") return;

        e.CellStyle.ForeColor = string.Equals(e.Value?.ToString(), "Aktif", StringComparison.Ordinal)
            ? Tema.Basari : Tema.MetinSoluk;
    }

    private object? Secili() => gridTanimlar.CurrentRow?.DataBoundItem;

    private void SecimGuncelle()
    {
        bool secili = Secili() != null;
        btnDuzenle.Enabled = secili;
        btnSil.Enabled = secili;
    }

    private async Task YeniAsync()
    {
        Form form = _sira switch
        {
            0 => new TarifeFormu(),
            1 => new VergiFormu(),
            _ => new KisaDonemFormu()
        };

        using (form)
        {
            if (form.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
        }
    }

    private async Task DuzenleAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        Form? form = null;
        switch (_sira)
        {
            case 0 when satir is TarifeGorunum tg:
            {
                var tarife = await _servis.TarifeGetirAsync(tg.Id);
                if (tarife != null) form = new TarifeFormu(tarife);
                break;
            }
            case 1 when satir is VergiGorunum vg:
            {
                var vergi = await _servis.VergiGetirAsync(vg.Id);
                if (vergi != null) form = new VergiFormu(vergi);
                break;
            }
            case 2 when satir is KisaDonemGorunum kg:
            {
                var oran = await _servis.KisaDonemGetirAsync(kg.Id);
                if (oran != null) form = new KisaDonemFormu(oran);
                break;
            }
        }

        if (form == null)
        {
            MessageBox.Show(this, "Kayıt bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using (form)
        {
            if (form.ShowDialog(FindForm()) == DialogResult.OK) await YukleAsync();
        }
    }

    private async Task SilAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        int id;
        string ad;
        switch (_sira)
        {
            case 0 when satir is TarifeGorunum tg:
                id = tg.Id;
                ad = $"{tg.UrunAdi} · {tg.Grup} · {tg.YasAraligi}";
                break;
            case 1 when satir is VergiGorunum vg:
                id = vg.Id;
                ad = vg.Ad;
                break;
            case 2 when satir is KisaDonemGorunum kg:
                id = kg.Id;
                ad = $"{kg.MaxGun} gün · %{kg.PrimOrani:0.##}";
                break;
            default:
                return;
        }

        var cevap = MessageBox.Show(this, $"'{ad}' kaydı silinsin mi?", "Kaydı Sil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (cevap != DialogResult.Yes) return;

        try
        {
            Sonuc sonuc = _sira switch
            {
                0 => await _servis.TarifeSilAsync(id),
                1 => await _servis.VergiSilAsync(id),
                _ => await _servis.KisaDonemSilAsync(id)
            };

            if (!sonuc.Basarili)
            {
                MessageBox.Show(this, sonuc.Mesaj, "Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await YukleAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Silme sırasında hata oluştu: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
