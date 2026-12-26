using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class AileBireyleriPenceresi : Form
{
    private readonly AileBireyiService _servis = new();
    private readonly int _policeId;

    public AileBireyleriPenceresi() : this(0, "", "")
    {
    }

    public AileBireyleriPenceresi(int policeId, string policeNo, string musteriAdSoyad)
    {
        _policeId = policeId;
        InitializeComponent();

        lblAlt.Text = $"{policeNo}  ·  {musteriAdSoyad}";

        Tema.GridUygula(gridAile);
        colDogum.DefaultCellStyle.Format = "dd.MM.yyyy";
        colAdSoyad.DefaultCellStyle.Font = Tema.Kalin;

        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
        btnEkle.Click += async (_, _) => await EkleAsync();
        btnDuzenle.Click += async (_, _) => await DuzenleAsync();
        btnSil.Click += async (_, _) => await SilAsync();
        gridAile.CellDoubleClick += async (_, e) =>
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
        var liste = await _servis.ListeleAsync(_policeId);
        gridAile.DataSource = liste;
        lblSayi.Text = liste.Count == 0
            ? "Bu poliçede henüz aile bireyi yok"
            : $"{liste.Count} aile bireyi";
    }

    private AileBireyi? Secili() => gridAile.CurrentRow?.DataBoundItem as AileBireyi;

    private async Task EkleAsync()
    {
        using var f = new AileBireyiFormu(_policeId);
        if (f.ShowDialog(this) == DialogResult.OK) await YukleAsync();
    }

    private async Task DuzenleAsync()
    {
        var a = Secili();
        if (a == null) return;

        using var f = new AileBireyiFormu(_policeId, a);
        if (f.ShowDialog(this) == DialogResult.OK) await YukleAsync();
    }

    private async Task SilAsync()
    {
        var a = Secili();
        if (a == null) return;

        var onay = MessageBox.Show(
            $"{a.AdSoyad} ({a.YakinlikMetni}) poliçeden çıkarılacak. Emin misiniz?",
            "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (onay != DialogResult.Yes) return;

        var sonuc = await _servis.SilAsync(a.Id);
        if (!sonuc.Basarili) MessageBox.Show(sonuc.Mesaj);
        await YukleAsync();
    }
}
