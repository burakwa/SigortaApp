#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class TeminatListeSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private Panel pnlArac;
    private AramaKutusu araTeminat;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnYeni;
    private YuvarlakButon btnDuzenle;
    private YuvarlakButon btnSil;
    private KartPanel kartTeminatlar;
    private DataGridView gridTeminatlar;
    private Label lblSayi;
    private DataGridViewTextBoxColumn colKod;
    private DataGridViewTextBoxColumn colAd;
    private DataGridViewTextBoxColumn colAciklama;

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
        araTeminat = new AramaKutusu();
        pnlButonlar = new FlowLayoutPanel();
        btnYeni = new YuvarlakButon();
        btnDuzenle = new YuvarlakButon();
        btnSil = new YuvarlakButon();
        kartTeminatlar = new KartPanel();
        gridTeminatlar = new DataGridView();
        lblSayi = new Label();
        colKod = new DataGridViewTextBoxColumn();
        colAd = new DataGridViewTextBoxColumn();
        colAciklama = new DataGridViewTextBoxColumn();
        pnlBaslik.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartTeminatlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridTeminatlar).BeginInit();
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
        lblAlt.Text = "Ürünlerde kullanılacak genel teminat kataloğu";

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Teminatlar";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        pnlArac.Dock = DockStyle.Top;
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(1100, 54);
        pnlArac.Controls.Add(pnlButonlar);
        pnlArac.Controls.Add(araTeminat);

        araTeminat.BackColor = Color.White;
        araTeminat.Ipucu = "Kod veya teminat adı ara...";
        araTeminat.Location = new Point(0, 4);
        araTeminat.Name = "araTeminat";
        araTeminat.Size = new Size(300, 38);
        araTeminat.TabIndex = 0;

        pnlButonlar.AutoSize = true;
        pnlButonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 4, 0, 0);
        pnlButonlar.Size = new Size(320, 54);
        pnlButonlar.TabIndex = 1;
        pnlButonlar.WrapContents = false;
        pnlButonlar.Controls.Add(btnYeni);
        pnlButonlar.Controls.Add(btnDuzenle);
        pnlButonlar.Controls.Add(btnSil);

        btnYeni.Margin = new Padding(8, 0, 0, 0);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(134, 38);
        btnYeni.TabIndex = 0;
        btnYeni.Text = "+  Yeni Teminat";

        btnDuzenle.Margin = new Padding(8, 0, 0, 0);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(88, 38);
        btnDuzenle.Stil = ButonStili.Ikincil;
        btnDuzenle.TabIndex = 1;
        btnDuzenle.Text = "Düzenle";

        btnSil.Margin = new Padding(8, 0, 0, 0);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(72, 38);
        btnSil.Stil = ButonStili.Tehlike;
        btnSil.TabIndex = 2;
        btnSil.Text = "Sil";

        kartTeminatlar.BackColor = Color.White;
        kartTeminatlar.Dock = DockStyle.Fill;
        kartTeminatlar.Name = "kartTeminatlar";
        kartTeminatlar.Controls.Add(gridTeminatlar);

        gridTeminatlar.AutoGenerateColumns = false;
        gridTeminatlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridTeminatlar.Columns.AddRange(new DataGridViewColumn[] { colKod, colAd, colAciklama });
        gridTeminatlar.Dock = DockStyle.Fill;
        gridTeminatlar.Name = "gridTeminatlar";

        colKod.DataPropertyName = "Kod";
        colKod.FillWeight = 16F;
        colKod.HeaderText = "KOD";
        colKod.Name = "colKod";

        colAd.DataPropertyName = "Ad";
        colAd.FillWeight = 30F;
        colAd.HeaderText = "TEMİNAT";
        colAd.Name = "colAd";

        colAciklama.DataPropertyName = "Aciklama";
        colAciklama.FillWeight = 54F;
        colAciklama.HeaderText = "AÇIKLAMA";
        colAciklama.Name = "colAciklama";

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
        Controls.Add(kartTeminatlar);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Controls.Add(pnlBaslik);
        Name = "TeminatListeSayfasi";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        kartTeminatlar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridTeminatlar).EndInit();
        ResumeLayout(false);
    }
}
