#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class RaporlarSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private TableLayoutPanel tlpKartlar;
    private OzetKarti kartPrim;
    private OzetKarti kartTahsilat;
    private OzetKarti kartHasar;
    private OzetKarti kartOran;
    private Panel pnlArac;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnCsv;
    private YuvarlakButon btnYenile;
    private KartPanel kartRapor;
    private Label lblRaporBaslik;
    private DataGridView gridUrun;
    private DataGridViewTextBoxColumn colKod;
    private DataGridViewTextBoxColumn colUrun;
    private DataGridViewTextBoxColumn colTur;
    private DataGridViewTextBoxColumn colPolice;
    private DataGridViewTextBoxColumn colAktif;
    private DataGridViewTextBoxColumn colPrim;
    private DataGridViewTextBoxColumn colTahsilat;
    private DataGridViewTextBoxColumn colHasar;
    private DataGridViewTextBoxColumn colOran;
    private Label lblBilgi;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlBaslik = new Panel();
        lblAlt = new Label();
        lblBaslik = new Label();
        tlpKartlar = new TableLayoutPanel();
        kartPrim = new OzetKarti();
        kartTahsilat = new OzetKarti();
        kartHasar = new OzetKarti();
        kartOran = new OzetKarti();
        pnlArac = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnCsv = new YuvarlakButon();
        btnYenile = new YuvarlakButon();
        kartRapor = new KartPanel();
        gridUrun = new DataGridView();
        colKod = new DataGridViewTextBoxColumn();
        colUrun = new DataGridViewTextBoxColumn();
        colTur = new DataGridViewTextBoxColumn();
        colPolice = new DataGridViewTextBoxColumn();
        colAktif = new DataGridViewTextBoxColumn();
        colPrim = new DataGridViewTextBoxColumn();
        colTahsilat = new DataGridViewTextBoxColumn();
        colHasar = new DataGridViewTextBoxColumn();
        colOran = new DataGridViewTextBoxColumn();
        lblRaporBaslik = new Label();
        lblBilgi = new Label();
        pnlBaslik.SuspendLayout();
        tlpKartlar.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartRapor.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridUrun).BeginInit();
        SuspendLayout();

        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Name = "pnlBaslik";
        pnlBaslik.Size = new Size(1100, 68);
        pnlBaslik.Controls.Add(lblAlt);
        pnlBaslik.Controls.Add(lblBaslik);

        lblAlt.AutoSize = false;
        lblAlt.Dock = DockStyle.Top;
        lblAlt.Font = new Font("Segoe UI", 9.25F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(1100, 22);
        lblAlt.Text = "Prim, tahsilat ve hasar performansını ürün bazında inceleyin";

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Raporlar";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        tlpKartlar.ColumnCount = 4;
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.Controls.Add(kartPrim, 0, 0);
        tlpKartlar.Controls.Add(kartTahsilat, 1, 0);
        tlpKartlar.Controls.Add(kartHasar, 2, 0);
        tlpKartlar.Controls.Add(kartOran, 3, 0);
        tlpKartlar.Dock = DockStyle.Top;
        tlpKartlar.Name = "tlpKartlar";
        tlpKartlar.Padding = new Padding(0, 0, 0, 14);
        tlpKartlar.RowCount = 1;
        tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKartlar.Size = new Size(1100, 124);

        kartPrim.Baslik = "POLİÇE PRİMİ";
        kartPrim.Deger = "–";
        kartPrim.Dock = DockStyle.Fill;
        kartPrim.Ikon = "\uE8A5";
        kartPrim.Margin = new Padding(0, 0, 12, 0);
        kartPrim.Name = "kartPrim";

        kartTahsilat.Baslik = "TAHSİLAT";
        kartTahsilat.Deger = "–";
        kartTahsilat.Dock = DockStyle.Fill;
        kartTahsilat.Ikon = "\uE8C7";
        kartTahsilat.IkonArkaRenk = Color.FromArgb(240, 253, 244);
        kartTahsilat.IkonRenk = Color.FromArgb(22, 163, 74);
        kartTahsilat.Margin = new Padding(0, 0, 12, 0);
        kartTahsilat.Name = "kartTahsilat";

        kartHasar.Baslik = "HASAR TOPLAMI";
        kartHasar.Deger = "–";
        kartHasar.Dock = DockStyle.Fill;
        kartHasar.Ikon = "\uE7BA";
        kartHasar.IkonArkaRenk = Color.FromArgb(255, 251, 235);
        kartHasar.IkonRenk = Color.FromArgb(217, 119, 6);
        kartHasar.Margin = new Padding(0, 0, 12, 0);
        kartHasar.Name = "kartHasar";

        kartOran.Baslik = "HASAR / PRİM ORANI";
        kartOran.Deger = "–";
        kartOran.Dock = DockStyle.Fill;
        kartOran.Ikon = "\uE8EF";
        kartOran.IkonArkaRenk = Color.FromArgb(245, 243, 255);
        kartOran.IkonRenk = Color.FromArgb(124, 58, 237);
        kartOran.Margin = new Padding(0);
        kartOran.Name = "kartOran";

        pnlArac.Dock = DockStyle.Top;
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(1100, 52);
        pnlArac.Controls.Add(pnlButonlar);

        pnlButonlar.AutoSize = true;
        pnlButonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 2, 0, 0);
        pnlButonlar.Size = new Size(256, 52);
        pnlButonlar.WrapContents = false;
        pnlButonlar.Controls.Add(btnCsv);
        pnlButonlar.Controls.Add(btnYenile);

        btnCsv.Margin = new Padding(8, 0, 0, 0);
        btnCsv.Name = "btnCsv";
        btnCsv.Size = new Size(144, 38);
        btnCsv.Text = "CSV Dışa Aktar";

        btnYenile.Margin = new Padding(8, 0, 0, 0);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(92, 38);
        btnYenile.Stil = ButonStili.Ikincil;
        btnYenile.Text = "Yenile";

        kartRapor.BackColor = Color.White;
        kartRapor.Dock = DockStyle.Fill;
        kartRapor.Margin = new Padding(0);
        kartRapor.Name = "kartRapor";
        kartRapor.Controls.Add(gridUrun);
        kartRapor.Controls.Add(lblRaporBaslik);

        lblRaporBaslik.AutoSize = false;
        lblRaporBaslik.Dock = DockStyle.Top;
        lblRaporBaslik.Font = new Font("Segoe UI Semibold", 11.5F);
        lblRaporBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblRaporBaslik.Name = "lblRaporBaslik";
        lblRaporBaslik.Padding = new Padding(12, 0, 0, 0);
        lblRaporBaslik.Size = new Size(1100, 42);
        lblRaporBaslik.Text = "Ürün Bazında Performans";
        lblRaporBaslik.TextAlign = ContentAlignment.MiddleLeft;

        gridUrun.AutoGenerateColumns = false;
        gridUrun.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridUrun.Columns.AddRange(new DataGridViewColumn[] { colKod, colUrun, colTur, colPolice, colAktif, colPrim, colTahsilat, colHasar, colOran });
        gridUrun.Dock = DockStyle.Fill;
        gridUrun.Name = "gridUrun";

        colKod.DataPropertyName = "UrunKodu";
        colKod.FillWeight = 8F;
        colKod.HeaderText = "KOD";
        colKod.Name = "colKod";

        colUrun.DataPropertyName = "UrunAdi";
        colUrun.FillWeight = 23F;
        colUrun.HeaderText = "ÜRÜN";
        colUrun.Name = "colUrun";

        colTur.DataPropertyName = "UrunTuru";
        colTur.FillWeight = 16F;
        colTur.HeaderText = "TÜR";
        colTur.Name = "colTur";

        colPolice.DataPropertyName = "PoliceSayisi";
        colPolice.FillWeight = 7F;
        colPolice.HeaderText = "POLİÇE";
        colPolice.Name = "colPolice";

        colAktif.DataPropertyName = "AktifPolice";
        colAktif.FillWeight = 7F;
        colAktif.HeaderText = "AKTİF";
        colAktif.Name = "colAktif";

        colPrim.DataPropertyName = "Prim";
        colPrim.FillWeight = 11F;
        colPrim.HeaderText = "PRİM (₺)";
        colPrim.Name = "colPrim";

        colTahsilat.DataPropertyName = "Tahsilat";
        colTahsilat.FillWeight = 11F;
        colTahsilat.HeaderText = "TAHSİLAT (₺)";
        colTahsilat.Name = "colTahsilat";

        colHasar.DataPropertyName = "Hasar";
        colHasar.FillWeight = 11F;
        colHasar.HeaderText = "HASAR (₺)";
        colHasar.Name = "colHasar";

        colOran.DataPropertyName = "HasarPrimOraniMetni";
        colOran.FillWeight = 9F;
        colOran.HeaderText = "HASAR / PRİM";
        colOran.Name = "colOran";

        lblBilgi.AutoSize = false;
        lblBilgi.Dock = DockStyle.Bottom;
        lblBilgi.Font = new Font("Segoe UI", 8.5F);
        lblBilgi.ForeColor = Color.FromArgb(100, 116, 139);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(1100, 28);
        lblBilgi.TextAlign = ContentAlignment.BottomLeft;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(kartRapor);
        Controls.Add(lblBilgi);
        Controls.Add(pnlArac);
        Controls.Add(tlpKartlar);
        Controls.Add(pnlBaslik);
        Name = "RaporlarSayfasi";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        tlpKartlar.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        kartRapor.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridUrun).EndInit();
        ResumeLayout(false);
    }
}
