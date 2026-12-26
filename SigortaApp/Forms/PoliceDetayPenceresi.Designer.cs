#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class PoliceDetayPenceresi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private TableLayoutPanel tlpKartlar;
    private OzetKarti kartPrim;
    private OzetKarti kartSure;
    private OzetKarti kartTeminat;
    private OzetKarti kartAile;
    private FlowLayoutPanel pnlSekmeler;
    private YuvarlakButon btnTeminatlar;
    private YuvarlakButon btnAile;
    private YuvarlakButon btnZeyiller;
    private YuvarlakButon btnHasarlar;
    private YuvarlakButon btnOdemeler;
    private YuvarlakButon btnTahsilEt;
    private KartPanel kartIcerik;
    private DataGridView gridIcerik;
    private Label lblBilgi;
    private Panel pnlAlt;
    private FlowLayoutPanel pnlAksiyonlar;
    private YuvarlakButon btnDuzenle;
    private YuvarlakButon btnTeklifeCevir;
    private YuvarlakButon btnYenile;
    private YuvarlakButon btnZeyil;
    private YuvarlakButon btnIptal;
    private YuvarlakButon btnKapat;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlBaslik = new Panel();
        lblBaslik = new Label();
        lblAlt = new Label();
        tlpKartlar = new TableLayoutPanel();
        kartPrim = new OzetKarti();
        kartSure = new OzetKarti();
        kartTeminat = new OzetKarti();
        kartAile = new OzetKarti();
        pnlSekmeler = new FlowLayoutPanel();
        btnTeminatlar = new YuvarlakButon();
        btnAile = new YuvarlakButon();
        btnZeyiller = new YuvarlakButon();
        btnHasarlar = new YuvarlakButon();
        btnOdemeler = new YuvarlakButon();
        btnTahsilEt = new YuvarlakButon();
        kartIcerik = new KartPanel();
        gridIcerik = new DataGridView();
        lblBilgi = new Label();
        pnlAlt = new Panel();
        pnlAksiyonlar = new FlowLayoutPanel();
        btnDuzenle = new YuvarlakButon();
        btnTeklifeCevir = new YuvarlakButon();
        btnYenile = new YuvarlakButon();
        btnZeyil = new YuvarlakButon();
        btnIptal = new YuvarlakButon();
        btnKapat = new YuvarlakButon();
        pnlBaslik.SuspendLayout();
        tlpKartlar.SuspendLayout();
        pnlSekmeler.SuspendLayout();
        kartIcerik.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridIcerik).BeginInit();
        pnlAlt.SuspendLayout();
        pnlAksiyonlar.SuspendLayout();
        SuspendLayout();

        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Name = "pnlBaslik";
        pnlBaslik.Size = new Size(944, 84);
        pnlBaslik.Controls.Add(lblAlt);
        pnlBaslik.Controls.Add(lblBaslik);

        lblAlt.AutoSize = false;
        lblAlt.Dock = DockStyle.Top;
        lblAlt.Font = new Font("Segoe UI", 9.75F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(944, 28);
        lblAlt.TextAlign = ContentAlignment.MiddleLeft;

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 20F);
        lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(944, 50);
        lblBaslik.Text = "Poliçe Detayı";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        tlpKartlar.ColumnCount = 4;
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.Controls.Add(kartPrim, 0, 0);
        tlpKartlar.Controls.Add(kartSure, 1, 0);
        tlpKartlar.Controls.Add(kartTeminat, 2, 0);
        tlpKartlar.Controls.Add(kartAile, 3, 0);
        tlpKartlar.Dock = DockStyle.Top;
        tlpKartlar.Name = "tlpKartlar";
        tlpKartlar.Padding = new Padding(0, 0, 0, 14);
        tlpKartlar.RowCount = 1;
        tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKartlar.Size = new Size(944, 130);

        kartPrim.Baslik = "POLİÇE PRİMİ";
        kartPrim.Deger = "–";
        kartPrim.Dock = DockStyle.Fill;
        kartPrim.Margin = new Padding(0, 0, 12, 0);
        kartPrim.Name = "kartPrim";

        kartSure.Baslik = "KALAN SÜRE";
        kartSure.Deger = "–";
        kartSure.Dock = DockStyle.Fill;
        kartSure.Margin = new Padding(0, 0, 12, 0);
        kartSure.Name = "kartSure";

        kartTeminat.Baslik = "AKTİF TEMİNAT";
        kartTeminat.Deger = "–";
        kartTeminat.Dock = DockStyle.Fill;
        kartTeminat.Margin = new Padding(0, 0, 12, 0);
        kartTeminat.Name = "kartTeminat";

        kartAile.Baslik = "AİLE BİREYİ";
        kartAile.Deger = "–";
        kartAile.Dock = DockStyle.Fill;
        kartAile.Margin = new Padding(0);
        kartAile.Name = "kartAile";

        pnlSekmeler.Dock = DockStyle.Top;
        pnlSekmeler.FlowDirection = FlowDirection.LeftToRight;
        pnlSekmeler.Name = "pnlSekmeler";
        pnlSekmeler.Padding = new Padding(0, 4, 0, 0);
        pnlSekmeler.Size = new Size(944, 56);
        pnlSekmeler.Controls.Add(btnTeminatlar);
        pnlSekmeler.Controls.Add(btnAile);
        pnlSekmeler.Controls.Add(btnZeyiller);
        pnlSekmeler.Controls.Add(btnHasarlar);
        pnlSekmeler.Controls.Add(btnOdemeler);
        pnlSekmeler.Controls.Add(btnTahsilEt);

        btnTeminatlar.Margin = new Padding(0, 0, 10, 0);
        btnTeminatlar.Name = "btnTeminatlar";
        btnTeminatlar.Size = new Size(160, 42);
        btnTeminatlar.Text = "Teminatlar";

        btnAile.Margin = new Padding(0, 0, 10, 0);
        btnAile.Name = "btnAile";
        btnAile.Size = new Size(140, 42);
        btnAile.Text = "Aile";

        btnZeyiller.Margin = new Padding(0, 0, 10, 0);
        btnZeyiller.Name = "btnZeyiller";
        btnZeyiller.Size = new Size(140, 42);
        btnZeyiller.Text = "Zeyiller";

        btnHasarlar.Margin = new Padding(0, 0, 10, 0);
        btnHasarlar.Name = "btnHasarlar";
        btnHasarlar.Size = new Size(140, 42);
        btnHasarlar.Text = "Hasarlar";

        btnOdemeler.Margin = new Padding(0, 0, 10, 0);
        btnOdemeler.Name = "btnOdemeler";
        btnOdemeler.Size = new Size(140, 42);
        btnOdemeler.Text = "Ödemeler";

        btnTahsilEt.Enabled = false;
        btnTahsilEt.Margin = new Padding(0);
        btnTahsilEt.Name = "btnTahsilEt";
        btnTahsilEt.Size = new Size(130, 42);
        btnTahsilEt.Text = "Tahsil Et";
        btnTahsilEt.Visible = false;

        kartIcerik.Dock = DockStyle.Fill;
        kartIcerik.Name = "kartIcerik";
        kartIcerik.Controls.Add(gridIcerik);

        gridIcerik.AutoGenerateColumns = false;
        gridIcerik.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridIcerik.Dock = DockStyle.Fill;
        gridIcerik.Name = "gridIcerik";

        lblBilgi.AutoSize = false;
        lblBilgi.Dock = DockStyle.Bottom;
        lblBilgi.Font = new Font("Segoe UI", 8.75F);
        lblBilgi.ForeColor = Color.FromArgb(100, 116, 139);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(944, 32);
        lblBilgi.TextAlign = ContentAlignment.BottomLeft;

        pnlAlt.BackColor = Color.FromArgb(249, 250, 251);
        pnlAlt.Controls.Add(pnlAksiyonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(944, 64);

        pnlAksiyonlar.Dock = DockStyle.Fill;
        pnlAksiyonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlAksiyonlar.Controls.Add(btnKapat);
        pnlAksiyonlar.Controls.Add(btnIptal);
        pnlAksiyonlar.Controls.Add(btnZeyil);
        pnlAksiyonlar.Controls.Add(btnYenile);
        pnlAksiyonlar.Controls.Add(btnTeklifeCevir);
        pnlAksiyonlar.Controls.Add(btnDuzenle);
        pnlAksiyonlar.Name = "pnlAksiyonlar";
        pnlAksiyonlar.Padding = new Padding(0, 10, 0, 10);

        btnKapat.Margin = new Padding(10, 0, 0, 0);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(100, 42);
        btnKapat.Stil = ButonStili.Ikincil;
        btnKapat.Text = "Kapat";

        btnIptal.Margin = new Padding(10, 0, 0, 0);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(110, 42);
        btnIptal.Stil = ButonStili.Tehlike;
        btnIptal.Text = "İptal Et";

        btnZeyil.Margin = new Padding(10, 0, 0, 0);
        btnZeyil.Name = "btnZeyil";
        btnZeyil.Size = new Size(120, 42);
        btnZeyil.Stil = ButonStili.Ikincil;
        btnZeyil.Text = "Zeyil Ekle";

        btnYenile.Margin = new Padding(10, 0, 0, 0);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(110, 42);
        btnYenile.Stil = ButonStili.Ikincil;
        btnYenile.Text = "Yenile";

        btnTeklifeCevir.Margin = new Padding(10, 0, 0, 0);
        btnTeklifeCevir.Name = "btnTeklifeCevir";
        btnTeklifeCevir.Size = new Size(150, 42);
        btnTeklifeCevir.Text = "Poliçeleştir";

        btnDuzenle.Margin = new Padding(10, 0, 0, 0);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(100, 42);
        btnDuzenle.Stil = ButonStili.Ikincil;
        btnDuzenle.Text = "Düzenle";

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(245, 246, 248);
        ClientSize = new Size(1000, 760);
        Controls.Add(kartIcerik);
        Controls.Add(lblBilgi);
        Controls.Add(pnlAlt);
        Controls.Add(pnlSekmeler);
        Controls.Add(tlpKartlar);
        Controls.Add(pnlBaslik);
        Font = new Font("Segoe UI", 9.75F);
        KeyPreview = true;
        MinimumSize = new Size(900, 640);
        Name = "PoliceDetayPenceresi";
        Padding = new Padding(28);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Poliçe Detayı";
        pnlBaslik.ResumeLayout(false);
        tlpKartlar.ResumeLayout(false);
        pnlSekmeler.ResumeLayout(false);
        kartIcerik.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridIcerik).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlAksiyonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
