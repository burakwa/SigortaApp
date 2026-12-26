#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class MusteriGecmisiPenceresi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private TableLayoutPanel tlpKartlar;
    private OzetKarti kartPolice;
    private OzetKarti kartPrim;
    private OzetKarti kartHasar;
    private OzetKarti kartOdenen;
    private FlowLayoutPanel pnlSekmeler;
    private YuvarlakButon btnPolice;
    private YuvarlakButon btnHasar;
    private KartPanel kartIcerik;
    private DataGridView gridPolice;
    private DataGridView gridHasar;
    private Label lblBilgi;
    private DataGridViewTextBoxColumn colPoliceNo;
    private DataGridViewTextBoxColumn colPoliceBaslangic;
    private DataGridViewTextBoxColumn colPoliceBitis;
    private DataGridViewTextBoxColumn colPolicePrim;
    private DataGridViewTextBoxColumn colPoliceDurum;
    private DataGridViewTextBoxColumn colHasarTarihi;
    private DataGridViewTextBoxColumn colHasarPoliceNo;
    private DataGridViewTextBoxColumn colHasarAciklama;
    private DataGridViewTextBoxColumn colHasarTutar;
    private DataGridViewTextBoxColumn colHasarDurum;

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
        kartPolice = new OzetKarti();
        kartPrim = new OzetKarti();
        kartHasar = new OzetKarti();
        kartOdenen = new OzetKarti();
        pnlSekmeler = new FlowLayoutPanel();
        btnPolice = new YuvarlakButon();
        btnHasar = new YuvarlakButon();
        kartIcerik = new KartPanel();
        gridPolice = new DataGridView();
        gridHasar = new DataGridView();
        lblBilgi = new Label();
        colPoliceNo = new DataGridViewTextBoxColumn();
        colPoliceBaslangic = new DataGridViewTextBoxColumn();
        colPoliceBitis = new DataGridViewTextBoxColumn();
        colPolicePrim = new DataGridViewTextBoxColumn();
        colPoliceDurum = new DataGridViewTextBoxColumn();
        colHasarTarihi = new DataGridViewTextBoxColumn();
        colHasarPoliceNo = new DataGridViewTextBoxColumn();
        colHasarAciklama = new DataGridViewTextBoxColumn();
        colHasarTutar = new DataGridViewTextBoxColumn();
        colHasarDurum = new DataGridViewTextBoxColumn();
        pnlBaslik.SuspendLayout();
        tlpKartlar.SuspendLayout();
        pnlSekmeler.SuspendLayout();
        kartIcerik.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridPolice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridHasar).BeginInit();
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

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 20F);
        lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(944, 50);
        lblBaslik.Text = "Müşteri Geçmişi";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        tlpKartlar.ColumnCount = 4;
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.Controls.Add(kartPolice, 0, 0);
        tlpKartlar.Controls.Add(kartPrim, 1, 0);
        tlpKartlar.Controls.Add(kartHasar, 2, 0);
        tlpKartlar.Controls.Add(kartOdenen, 3, 0);
        tlpKartlar.Dock = DockStyle.Top;
        tlpKartlar.Name = "tlpKartlar";
        tlpKartlar.Padding = new Padding(0, 0, 0, 14);
        tlpKartlar.RowCount = 1;
        tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKartlar.Size = new Size(944, 130);

        kartPolice.Baslik = "TOPLAM POLİÇE";
        kartPolice.Dock = DockStyle.Fill;
        kartPolice.Margin = new Padding(0, 0, 12, 0);
        kartPolice.Name = "kartPolice";

        kartPrim.Baslik = "TOPLAM PRİM";
        kartPrim.Dock = DockStyle.Fill;
        kartPrim.Margin = new Padding(0, 0, 12, 0);
        kartPrim.Name = "kartPrim";

        kartHasar.Baslik = "HASAR KAYDI";
        kartHasar.Dock = DockStyle.Fill;
        kartHasar.Margin = new Padding(0, 0, 12, 0);
        kartHasar.Name = "kartHasar";

        kartOdenen.Baslik = "ÖDENEN HASAR";
        kartOdenen.Dock = DockStyle.Fill;
        kartOdenen.Margin = new Padding(0);
        kartOdenen.Name = "kartOdenen";

        pnlSekmeler.Dock = DockStyle.Top;
        pnlSekmeler.FlowDirection = FlowDirection.LeftToRight;
        pnlSekmeler.Name = "pnlSekmeler";
        pnlSekmeler.Padding = new Padding(0, 4, 0, 0);
        pnlSekmeler.Size = new Size(944, 56);
        pnlSekmeler.Controls.Add(btnPolice);
        pnlSekmeler.Controls.Add(btnHasar);

        btnPolice.Margin = new Padding(0, 0, 10, 0);
        btnPolice.Name = "btnPolice";
        btnPolice.Size = new Size(160, 42);
        btnPolice.Text = "Poliçeler";

        btnHasar.Margin = new Padding(0, 0, 10, 0);
        btnHasar.Name = "btnHasar";
        btnHasar.Size = new Size(160, 42);
        btnHasar.Text = "Hasarlar";

        kartIcerik.Dock = DockStyle.Fill;
        kartIcerik.Name = "kartIcerik";
        kartIcerik.Controls.Add(gridPolice);
        kartIcerik.Controls.Add(gridHasar);

        gridPolice.AutoGenerateColumns = false;
        gridPolice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridPolice.Columns.AddRange(new DataGridViewColumn[] { colPoliceNo, colPoliceBaslangic, colPoliceBitis, colPolicePrim, colPoliceDurum });
        gridPolice.Dock = DockStyle.Fill;
        gridPolice.Name = "gridPolice";

        colPoliceNo.DataPropertyName = "PoliceNo";
        colPoliceNo.FillWeight = 20F;
        colPoliceNo.HeaderText = "POLİÇE NO";
        colPoliceNo.Name = "colPoliceNo";

        colPoliceBaslangic.DataPropertyName = "BaslangicTarihi";
        colPoliceBaslangic.FillWeight = 18F;
        colPoliceBaslangic.HeaderText = "BAŞLANGIÇ";
        colPoliceBaslangic.Name = "colPoliceBaslangic";

        colPoliceBitis.DataPropertyName = "BitisTarihi";
        colPoliceBitis.FillWeight = 18F;
        colPoliceBitis.HeaderText = "BİTİŞ";
        colPoliceBitis.Name = "colPoliceBitis";

        colPolicePrim.DataPropertyName = "Prim";
        colPolicePrim.FillWeight = 22F;
        colPolicePrim.HeaderText = "PRİM (₺)";
        colPolicePrim.Name = "colPolicePrim";

        colPoliceDurum.DataPropertyName = "Durum";
        colPoliceDurum.FillWeight = 22F;
        colPoliceDurum.HeaderText = "DURUM";
        colPoliceDurum.Name = "colPoliceDurum";

        gridHasar.AutoGenerateColumns = false;
        gridHasar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridHasar.Columns.AddRange(new DataGridViewColumn[] { colHasarTarihi, colHasarPoliceNo, colHasarAciklama, colHasarTutar, colHasarDurum });
        gridHasar.Dock = DockStyle.Fill;
        gridHasar.Name = "gridHasar";
        gridHasar.Visible = false;

        colHasarTarihi.DataPropertyName = "HasarTarihi";
        colHasarTarihi.FillWeight = 16F;
        colHasarTarihi.HeaderText = "HASAR TARİHİ";
        colHasarTarihi.Name = "colHasarTarihi";

        colHasarPoliceNo.DataPropertyName = "PoliceNo";
        colHasarPoliceNo.FillWeight = 18F;
        colHasarPoliceNo.HeaderText = "POLİÇE NO";
        colHasarPoliceNo.Name = "colHasarPoliceNo";

        colHasarAciklama.DataPropertyName = "Aciklama";
        colHasarAciklama.FillWeight = 34F;
        colHasarAciklama.HeaderText = "AÇIKLAMA";
        colHasarAciklama.Name = "colHasarAciklama";

        colHasarTutar.DataPropertyName = "Tutar";
        colHasarTutar.FillWeight = 16F;
        colHasarTutar.HeaderText = "TUTAR (₺)";
        colHasarTutar.Name = "colHasarTutar";

        colHasarDurum.DataPropertyName = "Durum";
        colHasarDurum.FillWeight = 16F;
        colHasarDurum.HeaderText = "DURUM";
        colHasarDurum.Name = "colHasarDurum";

        lblBilgi.AutoSize = false;
        lblBilgi.Dock = DockStyle.Bottom;
        lblBilgi.Font = new Font("Segoe UI", 8.75F);
        lblBilgi.ForeColor = Color.FromArgb(100, 116, 139);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(944, 32);
        lblBilgi.TextAlign = ContentAlignment.BottomLeft;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(245, 246, 248);
        ClientSize = new Size(1000, 720);
        Controls.Add(kartIcerik);
        Controls.Add(lblBilgi);
        Controls.Add(pnlSekmeler);
        Controls.Add(tlpKartlar);
        Controls.Add(pnlBaslik);
        Font = new Font("Segoe UI", 9.75F);
        KeyPreview = true;
        MinimumSize = new Size(900, 620);
        Name = "MusteriGecmisiPenceresi";
        Padding = new Padding(28);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Müşteri Geçmişi";
        pnlBaslik.ResumeLayout(false);
        tlpKartlar.ResumeLayout(false);
        pnlSekmeler.ResumeLayout(false);
        kartIcerik.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridPolice).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridHasar).EndInit();
        ResumeLayout(false);
    }
}
