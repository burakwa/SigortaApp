using SigortaApp.Models;
using SigortaApp.Services;
using SigortaApp.UI;

namespace SigortaApp.Forms;

public partial class MusteriGecmisiPenceresi : Form
{
    private readonly MusteriGecmisService _servis = new();
    private readonly int _musteriId;
    private MusteriGecmisi? _gecmis;

    public MusteriGecmisiPenceresi() : this(0)
    {
    }

    public MusteriGecmisiPenceresi(int musteriId)
    {
        _musteriId = musteriId;
        InitializeComponent();

        Tema.GridUygula(gridPolice);
        Tema.GridUygula(gridHasar);

        colPoliceBaslangic.DefaultCellStyle.Format = "dd.MM.yyyy";
        colPoliceBitis.DefaultCellStyle.Format = "dd.MM.yyyy";
        colPolicePrim.DefaultCellStyle.Format = "N2";
        colPoliceNo.DefaultCellStyle.Font = Tema.Kalin;
        colHasarTarihi.DefaultCellStyle.Format = "dd.MM.yyyy";
        colHasarTutar.DefaultCellStyle.Format = "N2";
        colHasarPoliceNo.DefaultCellStyle.Font = Tema.Kalin;

        gridPolice.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || gridPolice.Columns[e.ColumnIndex].DataPropertyName != "Durum") return;
            e.CellStyle.Font = Tema.Kalin;
            e.CellStyle.ForeColor = Tema.PoliceDurumRengi(e.Value as string ?? "");
        };
        gridHasar.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || gridHasar.Columns[e.ColumnIndex].DataPropertyName != "Durum") return;
            e.CellStyle.Font = Tema.Kalin;
            e.CellStyle.ForeColor = Tema.HasarDurumRengi(e.Value as string ?? "");
        };

        keyPreviewHandler();
        btnPolice.Click += (_, _) => Sekme(0);
        btnHasar.Click += (_, _) => Sekme(1);
        Sekme(0);
    }

    private void keyPreviewHandler()
    {
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        _gecmis = await _servis.GetirAsync(_musteriId);
        if (_gecmis == null)
        {
            MessageBox.Show("Müşteri bulunamadı.");
            Close();
            return;
        }

        var m = _gecmis.Musteri;
        lblBaslik.Text = m.AdSoyad;
        lblAlt.Text = $"Müşteri geçmişi  ·  T.C. {m.TcKimlikNo}  ·  {m.Telefon}  ·  Kayıt: {m.KayitTarihi:dd.MM.yyyy}";

        kartPolice.Deger = _gecmis.Policeler.Count.ToString();
        kartPolice.Alt = $"{_gecmis.AktifPoliceSayisi} aktif";

        kartPrim.Deger = $"{_gecmis.ToplamPrim:N2} ₺";
        kartPrim.Alt = "iptal edilenler hariç";

        kartHasar.Deger = _gecmis.Hasarlar.Count.ToString();
        kartHasar.Alt = $"{_gecmis.BekleyenHasarSayisi} beklemede";

        kartOdenen.Deger = $"{_gecmis.OdenenHasarTutari:N2} ₺";
        kartOdenen.Alt = $"{_gecmis.OdenenHasarSayisi} ödenen kayıt";

        btnPolice.Text = $"Poliçeler ({_gecmis.Policeler.Count})";
        btnHasar.Text = $"Hasarlar ({_gecmis.Hasarlar.Count})";

        gridPolice.DataSource = _gecmis.Policeler;
        gridHasar.DataSource = _gecmis.Hasarlar;
        Sekme(0);
    }

    private void Sekme(int sira)
    {
        gridPolice.Visible = sira == 0;
        gridHasar.Visible = sira == 1;
        btnPolice.Stil = sira == 0 ? ButonStili.Birincil : ButonStili.Ikincil;
        btnHasar.Stil = sira == 1 ? ButonStili.Birincil : ButonStili.Ikincil;

        if (_gecmis == null)
        {
            lblBilgi.Text = "";
            return;
        }

        lblBilgi.Text = sira == 0
            ? (_gecmis.Policeler.Count == 0 ? "Bu müşterinin poliçesi bulunmuyor" : $"{_gecmis.Policeler.Count} poliçe")
            : (_gecmis.Hasarlar.Count == 0 ? "Bu müşterinin hasar kaydı bulunmuyor" : $"{_gecmis.Hasarlar.Count} hasar kaydı");
    }
}
