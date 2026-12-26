#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class UrunListeSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private Panel pnlArac;
    private AramaKutusu araUrun;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnYeni;
    private YuvarlakButon btnDuzenle;
    private YuvarlakButon btnTeminat;
    private YuvarlakButon btnDurum;
    private KartPanel kartUrunler;
    private DataGridView gridUrunler;
    private Label lblSayi;
    private DataGridViewTextBoxColumn colKod;
    private DataGridViewTextBoxColumn colAd;
    private DataGridViewTextBoxColumn colTur;
    private DataGridViewTextBoxColumn colTeminatSayisi;
    private DataGridViewTextBoxColumn colDurum;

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
        pnlArac = new Panel();
        araUrun = new AramaKutusu();
        pnlButonlar = new FlowLayoutPanel();
        btnYeni = new YuvarlakButon();
        btnDuzenle = new YuvarlakButon();
        btnTeminat = new YuvarlakButon();
        btnDurum = new YuvarlakButon();
        kartUrunler = new KartPanel();
        gridUrunler = new DataGridView();
        lblSayi = new Label();
        colKod = new DataGridViewTextBoxColumn();
        colAd = new DataGridViewTextBoxColumn();
        colTur = new DataGridViewTextBoxColumn();
        colTeminatSayisi = new DataGridViewTextBoxColumn();
        colDurum = new DataGridViewTextBoxColumn();
        pnlBaslik.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartUrunler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridUrunler).BeginInit();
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
        lblAlt.Text = "Sigorta ürünlerini ve teminat koşullarını yönetin";

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Ürünler";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        pnlArac.Dock = DockStyle.Top;
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(1100, 54);
        pnlArac.Controls.Add(pnlButonlar);
        pnlArac.Controls.Add(araUrun);

        araUrun.BackColor = Color.White;
        araUrun.Ipucu = "Kod veya ürün adı ara...";
        araUrun.Location = new Point(0, 4);
        araUrun.Name = "araUrun";
        araUrun.Size = new Size(280, 38);
        araUrun.TabIndex = 0;

        pnlButonlar.AutoSize = true;
        pnlButonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 4, 0, 0);
        pnlButonlar.Size = new Size(460, 54);
        pnlButonlar.TabIndex = 1;
        pnlButonlar.WrapContents = false;
        pnlButonlar.Controls.Add(btnYeni);
        pnlButonlar.Controls.Add(btnDuzenle);
        pnlButonlar.Controls.Add(btnTeminat);
        pnlButonlar.Controls.Add(btnDurum);

        btnYeni.Margin = new Padding(8, 0, 0, 0);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(118, 38);
        btnYeni.TabIndex = 0;
        btnYeni.Text = "+  Yeni Ürün";

        btnDuzenle.Margin = new Padding(8, 0, 0, 0);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(86, 38);
        btnDuzenle.Stil = ButonStili.Ikincil;
        btnDuzenle.TabIndex = 1;
        btnDuzenle.Text = "Düzenle";

        btnTeminat.Margin = new Padding(8, 0, 0, 0);
        btnTeminat.Name = "btnTeminat";
        btnTeminat.Size = new Size(106, 38);
        btnTeminat.Stil = ButonStili.Ikincil;
        btnTeminat.TabIndex = 2;
        btnTeminat.Text = "Teminatlar";

        btnDurum.Margin = new Padding(8, 0, 0, 0);
        btnDurum.Name = "btnDurum";
        btnDurum.Size = new Size(110, 38);
        btnDurum.Stil = ButonStili.Ikincil;
        btnDurum.TabIndex = 3;
        btnDurum.Text = "Aktif / Pasif";

        kartUrunler.BackColor = Color.White;
        kartUrunler.Dock = DockStyle.Fill;
        kartUrunler.Name = "kartUrunler";
        kartUrunler.Controls.Add(gridUrunler);

        gridUrunler.AutoGenerateColumns = false;
        gridUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridUrunler.Columns.AddRange(new DataGridViewColumn[] { colKod, colAd, colTur, colTeminatSayisi, colDurum });
        gridUrunler.Dock = DockStyle.Fill;
        gridUrunler.Name = "gridUrunler";

        colKod.DataPropertyName = "Kod";
        colKod.FillWeight = 14F;
        colKod.HeaderText = "KOD";
        colKod.Name = "colKod";

        colAd.DataPropertyName = "Ad";
        colAd.FillWeight = 32F;
        colAd.HeaderText = "ÜRÜN ADI";
        colAd.Name = "colAd";

        colTur.DataPropertyName = "Tur";
        colTur.FillWeight = 24F;
        colTur.HeaderText = "TÜR";
        colTur.Name = "colTur";

        colTeminatSayisi.DataPropertyName = "TeminatSayisi";
        colTeminatSayisi.FillWeight = 15F;
        colTeminatSayisi.HeaderText = "TEMİNAT SAYISI";
        colTeminatSayisi.Name = "colTeminatSayisi";

        colDurum.DataPropertyName = "Durum";
        colDurum.FillWeight = 15F;
        colDurum.HeaderText = "DURUM";
        colDurum.Name = "colDurum";

        lblSayi.AutoSize = false;
        lblSayi.Dock = DockStyle.Bottom;
        lblSayi.Font = new Font("Segoe UI", 8.5F);
        lblSayi.ForeColor = Color.FromArgb(100, 116, 139);
        lblSayi.Name = "lblSayi";
        lblSayi.Size = new Size(1100, 28);
        lblSayi.TextAlign = ContentAlignment.BottomLeft;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(kartUrunler);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Controls.Add(pnlBaslik);
        Name = "UrunListeSayfasi";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        kartUrunler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridUrunler).EndInit();
        ResumeLayout(false);
    }
}
