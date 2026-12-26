#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class AnaSayfa
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private TableLayoutPanel tlpKartlar;
    private OzetKarti kartMusteri;
    private OzetKarti kartPolice;
    private OzetKarti kartHasar;
    private OzetKarti kartYenileme;
    private TableLayoutPanel tlpIcerik;
    private KartPanel kartYenilemeler;
    private Label lblYenilemeBaslik;
    private DataGridView gridYenilemeler;
    private DataGridViewTextBoxColumn colKalan;
    private DataGridViewTextBoxColumn colPoliceNo;
    private DataGridViewTextBoxColumn colMusteri;
    private DataGridViewTextBoxColumn colTelefon;
    private DataGridViewTextBoxColumn colBitis;
    private DataGridViewTextBoxColumn colPrim;
    private KartPanel kartHasarlar;
    private Label lblHasarlarBaslik;
    private DataGridView gridHasarlar;
    private DataGridViewTextBoxColumn colHasarTarihi;
    private DataGridViewTextBoxColumn colHasarPoliceNo;
    private DataGridViewTextBoxColumn colHasarMusteri;
    private DataGridViewTextBoxColumn colHasarTutar;
    private DataGridViewTextBoxColumn colHasarDurum;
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
        kartMusteri = new OzetKarti();
        kartPolice = new OzetKarti();
        kartHasar = new OzetKarti();
        kartYenileme = new OzetKarti();
        tlpIcerik = new TableLayoutPanel();
        kartYenilemeler = new KartPanel();
        gridYenilemeler = new DataGridView();
        colKalan = new DataGridViewTextBoxColumn();
        colPoliceNo = new DataGridViewTextBoxColumn();
        colMusteri = new DataGridViewTextBoxColumn();
        colTelefon = new DataGridViewTextBoxColumn();
        colBitis = new DataGridViewTextBoxColumn();
        colPrim = new DataGridViewTextBoxColumn();
        lblYenilemeBaslik = new Label();
        kartHasarlar = new KartPanel();
        gridHasarlar = new DataGridView();
        colHasarTarihi = new DataGridViewTextBoxColumn();
        colHasarPoliceNo = new DataGridViewTextBoxColumn();
        colHasarMusteri = new DataGridViewTextBoxColumn();
        colHasarTutar = new DataGridViewTextBoxColumn();
        colHasarDurum = new DataGridViewTextBoxColumn();
        lblHasarlarBaslik = new Label();
        lblBilgi = new Label();
        pnlBaslik.SuspendLayout();
        tlpKartlar.SuspendLayout();
        tlpIcerik.SuspendLayout();
        kartYenilemeler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridYenilemeler).BeginInit();
        kartHasarlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridHasarlar).BeginInit();
        SuspendLayout();

        pnlBaslik.Controls.Add(lblAlt);
        pnlBaslik.Controls.Add(lblBaslik);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Name = "pnlBaslik";
        pnlBaslik.Size = new Size(1100, 68);

        lblAlt.AutoSize = false;
        lblAlt.Dock = DockStyle.Top;
        lblAlt.Font = new Font("Segoe UI", 9.25F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(1100, 22);

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Ana Sayfa";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        tlpKartlar.ColumnCount = 4;
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKartlar.Controls.Add(kartMusteri, 0, 0);
        tlpKartlar.Controls.Add(kartPolice, 1, 0);
        tlpKartlar.Controls.Add(kartHasar, 2, 0);
        tlpKartlar.Controls.Add(kartYenileme, 3, 0);
        tlpKartlar.Dock = DockStyle.Top;
        tlpKartlar.Name = "tlpKartlar";
        tlpKartlar.Padding = new Padding(0, 0, 0, 14);
        tlpKartlar.RowCount = 1;
        tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKartlar.Size = new Size(1100, 124);

        kartMusteri.Alt = "kayıtlı müşteri";
        kartMusteri.Baslik = "MÜŞTERİ";
        kartMusteri.Deger = "–";
        kartMusteri.Dock = DockStyle.Fill;
        kartMusteri.Ikon = "\uE716";
        kartMusteri.Margin = new Padding(0, 0, 12, 0);
        kartMusteri.Name = "kartMusteri";

        kartPolice.Alt = "bağlı, vadesi gelmemiş";
        kartPolice.Baslik = "AKTİF POLİÇE";
        kartPolice.Deger = "–";
        kartPolice.Dock = DockStyle.Fill;
        kartPolice.Ikon = "\uE8A5";
        kartPolice.IkonArkaRenk = Color.FromArgb(240, 253, 244);
        kartPolice.IkonRenk = Color.FromArgb(22, 163, 74);
        kartPolice.Margin = new Padding(0, 0, 12, 0);
        kartPolice.Name = "kartPolice";

        kartHasar.Alt = "onay bekliyor";
        kartHasar.Baslik = "BEKLEYEN HASAR";
        kartHasar.Deger = "–";
        kartHasar.Dock = DockStyle.Fill;
        kartHasar.Ikon = "\uE7BA";
        kartHasar.IkonArkaRenk = Color.FromArgb(255, 251, 235);
        kartHasar.IkonRenk = Color.FromArgb(217, 119, 6);
        kartHasar.Margin = new Padding(0, 0, 12, 0);
        kartHasar.Name = "kartHasar";

        kartYenileme.Alt = "vadesi geçmiş";
        kartYenileme.Baslik = "YAKLAŞAN YENİLEME";
        kartYenileme.Deger = "–";
        kartYenileme.Dock = DockStyle.Fill;
        kartYenileme.Ikon = "\uE823";
        kartYenileme.IkonArkaRenk = Color.FromArgb(245, 243, 255);
        kartYenileme.IkonRenk = Color.FromArgb(124, 58, 237);
        kartYenileme.Margin = new Padding(0);
        kartYenileme.Name = "kartYenileme";

        tlpIcerik.ColumnCount = 2;
        tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
        tlpIcerik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        tlpIcerik.Controls.Add(kartYenilemeler, 0, 0);
        tlpIcerik.Controls.Add(kartHasarlar, 1, 0);
        tlpIcerik.Dock = DockStyle.Fill;
        tlpIcerik.Name = "tlpIcerik";
        tlpIcerik.RowCount = 1;
        tlpIcerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpIcerik.Size = new Size(1100, 540);

        kartYenilemeler.Dock = DockStyle.Fill;
        kartYenilemeler.Margin = new Padding(0, 0, 6, 0);
        kartYenilemeler.Name = "kartYenilemeler";
        kartYenilemeler.Controls.Add(gridYenilemeler);
        kartYenilemeler.Controls.Add(lblYenilemeBaslik);

        lblYenilemeBaslik.AutoSize = false;
        lblYenilemeBaslik.Dock = DockStyle.Top;
        lblYenilemeBaslik.Font = new Font("Segoe UI Semibold", 11.5F);
        lblYenilemeBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblYenilemeBaslik.Name = "lblYenilemeBaslik";
        lblYenilemeBaslik.Padding = new Padding(12, 0, 0, 0);
        lblYenilemeBaslik.Size = new Size(600, 42);
        lblYenilemeBaslik.Text = "Yenileme Takibi";
        lblYenilemeBaslik.TextAlign = ContentAlignment.MiddleLeft;

        gridYenilemeler.AutoGenerateColumns = false;
        gridYenilemeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridYenilemeler.Columns.AddRange(new DataGridViewColumn[] { colKalan, colPoliceNo, colMusteri, colTelefon, colBitis, colPrim });
        gridYenilemeler.Dock = DockStyle.Fill;
        gridYenilemeler.Name = "gridYenilemeler";

        colKalan.DataPropertyName = "Kalan";
        colKalan.FillWeight = 14F;
        colKalan.HeaderText = "KALAN";
        colKalan.Name = "colKalan";

        colPoliceNo.DataPropertyName = "PoliceNo";
        colPoliceNo.FillWeight = 19F;
        colPoliceNo.HeaderText = "POLİÇE NO";
        colPoliceNo.Name = "colPoliceNo";

        colMusteri.DataPropertyName = "MusteriAdSoyad";
        colMusteri.FillWeight = 23F;
        colMusteri.HeaderText = "MÜŞTERİ";
        colMusteri.Name = "colMusteri";

        colTelefon.DataPropertyName = "Telefon";
        colTelefon.FillWeight = 16F;
        colTelefon.HeaderText = "TELEFON";
        colTelefon.Name = "colTelefon";

        colBitis.DataPropertyName = "BitisTarihi";
        colBitis.DefaultCellStyle.Format = "dd.MM.yyyy";
        colBitis.FillWeight = 14F;
        colBitis.HeaderText = "BİTİŞ";
        colBitis.Name = "colBitis";

        colPrim.DataPropertyName = "Prim";
        colPrim.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colPrim.DefaultCellStyle.Format = "N2";
        colPrim.DefaultCellStyle.Padding = new Padding(0, 0, 14, 0);
        colPrim.FillWeight = 14F;
        colPrim.HeaderText = "PRİM (₺)";
        colPrim.Name = "colPrim";

        kartHasarlar.Dock = DockStyle.Fill;
        kartHasarlar.Margin = new Padding(6, 0, 0, 0);
        kartHasarlar.Name = "kartHasarlar";
        kartHasarlar.Controls.Add(gridHasarlar);
        kartHasarlar.Controls.Add(lblHasarlarBaslik);

        lblHasarlarBaslik.AutoSize = false;
        lblHasarlarBaslik.Dock = DockStyle.Top;
        lblHasarlarBaslik.Font = new Font("Segoe UI Semibold", 11.5F);
        lblHasarlarBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblHasarlarBaslik.Name = "lblHasarlarBaslik";
        lblHasarlarBaslik.Padding = new Padding(12, 0, 0, 0);
        lblHasarlarBaslik.Size = new Size(480, 42);
        lblHasarlarBaslik.Text = "Son Hasarlar";
        lblHasarlarBaslik.TextAlign = ContentAlignment.MiddleLeft;

        gridHasarlar.AutoGenerateColumns = false;
        gridHasarlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridHasarlar.Columns.AddRange(new DataGridViewColumn[] { colHasarTarihi, colHasarPoliceNo, colHasarMusteri, colHasarTutar, colHasarDurum });
        gridHasarlar.Dock = DockStyle.Fill;
        gridHasarlar.Name = "gridHasarlar";

        colHasarTarihi.DataPropertyName = "HasarTarihi";
        colHasarTarihi.DefaultCellStyle.Format = "dd.MM.yyyy";
        colHasarTarihi.FillWeight = 18F;
        colHasarTarihi.HeaderText = "TARİH";
        colHasarTarihi.Name = "colHasarTarihi";

        colHasarPoliceNo.DataPropertyName = "PoliceNo";
        colHasarPoliceNo.FillWeight = 23F;
        colHasarPoliceNo.HeaderText = "POLİÇE NO";
        colHasarPoliceNo.Name = "colHasarPoliceNo";

        colHasarMusteri.DataPropertyName = "MusteriAdSoyad";
        colHasarMusteri.FillWeight = 26F;
        colHasarMusteri.HeaderText = "MÜŞTERİ";
        colHasarMusteri.Name = "colHasarMusteri";

        colHasarTutar.DataPropertyName = "Tutar";
        colHasarTutar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colHasarTutar.DefaultCellStyle.Format = "N2";
        colHasarTutar.DefaultCellStyle.Padding = new Padding(0, 0, 14, 0);
        colHasarTutar.FillWeight = 17F;
        colHasarTutar.HeaderText = "TUTAR (₺)";
        colHasarTutar.Name = "colHasarTutar";

        colHasarDurum.DataPropertyName = "Durum";
        colHasarDurum.FillWeight = 16F;
        colHasarDurum.HeaderText = "DURUM";
        colHasarDurum.Name = "colHasarDurum";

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
        Controls.Add(tlpIcerik);
        Controls.Add(lblBilgi);
        Controls.Add(tlpKartlar);
        Controls.Add(pnlBaslik);
        Name = "AnaSayfa";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        tlpKartlar.ResumeLayout(false);
        tlpIcerik.ResumeLayout(false);
        kartYenilemeler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridYenilemeler).EndInit();
        kartHasarlar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridHasarlar).EndInit();
        ResumeLayout(false);
    }
}
