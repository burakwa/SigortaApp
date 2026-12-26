using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class UrunTeminatlariPenceresi : Form
{
    private readonly UrunService _servis = new();
    private readonly int _urunId;

    public UrunTeminatlariPenceresi() : this(0, "")
    {
    }

    public UrunTeminatlariPenceresi(int urunId, string urunAdi)
    {
        _urunId = urunId;
        InitializeComponent();

        lblAlt.Text = $"{urunAdi}  ·  Değişiklikler yalnızca yeni poliçeleri etkiler";

        Tema.GridUygula(gridTeminatlar);
        colTeminat.DefaultCellStyle.Font = Tema.Kalin;

        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
        btnEkle.Click += async (_, _) => await EkleAsync();
        btnDuzenle.Click += async (_, _) => await DuzenleAsync();
        btnCikar.Click += async (_, _) => await CikarAsync();
        gridTeminatlar.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await DuzenleAsync();
        };
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await YukleAsync();
    }

    private async Task YukleAsync()
    {
        var liste = await _servis.TeminatlariListeleAsync(_urunId);
        gridTeminatlar.DataSource = liste;
        lblSayi.Text = liste.Count == 0
            ? "Bu ürüne henüz teminat eklenmedi"
            : $"{liste.Count} teminat tanımlı";
    }

    private UrunTeminatSatiri? Secili() => gridTeminatlar.CurrentRow?.DataBoundItem as UrunTeminatSatiri;

    private async Task EkleAsync()
    {
        using var f = new UrunTeminatiFormu(_urunId);
        if (f.ShowDialog(this) == DialogResult.OK) await YukleAsync();
    }

    private async Task DuzenleAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        var ut = await _servis.TeminatGetirAsync(satir.Id);
        if (ut == null) return;

        using var f = new UrunTeminatiFormu(_urunId, ut, satir.TeminatAdi);
        if (f.ShowDialog(this) == DialogResult.OK) await YukleAsync();
    }

    private async Task CikarAsync()
    {
        var satir = Secili();
        if (satir == null) return;

        var onay = MessageBox.Show(
            $"{satir.TeminatAdi} teminatı üründen çıkarılacak. Mevcut poliçeler etkilenmez. Emin misiniz?",
            "Çıkarma onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (onay != DialogResult.Yes) return;

        var sonuc = await _servis.TeminatCikarAsync(satir.Id);
        if (!sonuc.Basarili) MessageBox.Show(sonuc.Mesaj);
        await YukleAsync();
    }
}
