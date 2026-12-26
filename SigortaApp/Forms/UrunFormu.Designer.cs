#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class UrunFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblKodEtiket;
    private TextBox txtKod;
    private Label lblAdEtiket;
    private TextBox txtAd;
    private Label lblTurEtiket;
    private ComboBox cmbTur;
    private Label lblAciklamaEtiket;
    private TextBox txtAciklama;
    private Label lblHata;
    private Panel pnlAlt;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnKaydet;
    private YuvarlakButon btnIptal;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlAlanlar = new FlowLayoutPanel();
        lblBaslik = new Label();
        lblAlt = new Label();
        lblKodEtiket = new Label();
        txtKod = new TextBox();
        lblAdEtiket = new Label();
        txtAd = new TextBox();
        lblTurEtiket = new Label();
        cmbTur = new ComboBox();
        lblAciklamaEtiket = new Label();
        txtAciklama = new TextBox();
        lblHata = new Label();
        pnlAlt = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnKaydet = new YuvarlakButon();
        btnIptal = new YuvarlakButon();
        pnlAlanlar.SuspendLayout();
        pnlAlt.SuspendLayout();
        pnlButonlar.SuspendLayout();
        SuspendLayout();
        // 
        // pnlAlanlar
        // 
        pnlAlanlar.AutoScroll = true;
        pnlAlanlar.BackColor = Color.White;
        pnlAlanlar.Controls.Add(lblBaslik);
        pnlAlanlar.Controls.Add(lblAlt);
        pnlAlanlar.Controls.Add(lblKodEtiket);
        pnlAlanlar.Controls.Add(txtKod);
        pnlAlanlar.Controls.Add(lblAdEtiket);
        pnlAlanlar.Controls.Add(txtAd);
        pnlAlanlar.Controls.Add(lblTurEtiket);
        pnlAlanlar.Controls.Add(cmbTur);
        pnlAlanlar.Controls.Add(lblAciklamaEtiket);
        pnlAlanlar.Controls.Add(txtAciklama);
        pnlAlanlar.Controls.Add(lblHata);
        pnlAlanlar.Dock = DockStyle.Fill;
        pnlAlanlar.FlowDirection = FlowDirection.TopDown;
        pnlAlanlar.Location = new Point(0, 0);
        pnlAlanlar.Name = "pnlAlanlar";
        pnlAlanlar.Padding = new Padding(24, 18, 24, 8);
        pnlAlanlar.Size = new Size(440, 532);
        pnlAlanlar.TabIndex = 0;
        pnlAlanlar.WrapContents = false;
        // 
        // lblBaslik
        // 
        lblBaslik.Font = new Font("Segoe UI Semibold", 18F);
        lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblBaslik.Location = new Point(24, 18);
        lblBaslik.Margin = new Padding(0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(390, 38);
        lblBaslik.TabIndex = 0;
        // 
        // lblAlt
        // 
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Location = new Point(24, 56);
        lblAlt.Margin = new Padding(0, 0, 0, 12);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(390, 20);
        lblAlt.TabIndex = 1;
        // 
        // lblKodEtiket
        // 
        lblKodEtiket.Font = new Font("Segoe UI", 8.75F);
        lblKodEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblKodEtiket.Location = new Point(24, 88);
        lblKodEtiket.Margin = new Padding(0, 0, 0, 2);
        lblKodEtiket.Name = "lblKodEtiket";
        lblKodEtiket.Size = new Size(390, 18);
        lblKodEtiket.TabIndex = 2;
        lblKodEtiket.Text = "Ürün Kodu";
        // 
        // txtKod
        // 
        txtKod.BorderStyle = BorderStyle.FixedSingle;
        txtKod.Location = new Point(24, 108);
        txtKod.Margin = new Padding(0, 0, 0, 8);
        txtKod.MaxLength = 20;
        txtKod.Name = "txtKod";
        txtKod.PlaceholderText = "ör. TSS-01";
        txtKod.Size = new Size(390, 25);
        txtKod.TabIndex = 3;
        // 
        // lblAdEtiket
        // 
        lblAdEtiket.Font = new Font("Segoe UI", 8.75F);
        lblAdEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblAdEtiket.Location = new Point(24, 141);
        lblAdEtiket.Margin = new Padding(0, 0, 0, 2);
        lblAdEtiket.Name = "lblAdEtiket";
        lblAdEtiket.Size = new Size(390, 18);
        lblAdEtiket.TabIndex = 4;
        lblAdEtiket.Text = "Ürün Adı";
        // 
        // txtAd
        // 
        txtAd.BorderStyle = BorderStyle.FixedSingle;
        txtAd.Location = new Point(24, 161);
        txtAd.Margin = new Padding(0, 0, 0, 8);
        txtAd.MaxLength = 80;
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(390, 25);
        txtAd.TabIndex = 5;
        // 
        // lblTurEtiket
        // 
        lblTurEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTurEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTurEtiket.Location = new Point(24, 194);
        lblTurEtiket.Margin = new Padding(0, 0, 0, 2);
        lblTurEtiket.Name = "lblTurEtiket";
        lblTurEtiket.Size = new Size(390, 18);
        lblTurEtiket.TabIndex = 6;
        lblTurEtiket.Text = "Ürün Türü";
        // 
        // cmbTur
        // 
        cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTur.Location = new Point(24, 214);
        cmbTur.Margin = new Padding(0, 0, 0, 8);
        cmbTur.Name = "cmbTur";
        cmbTur.Size = new Size(390, 25);
        cmbTur.TabIndex = 7;
        // 
        // lblAciklamaEtiket
        // 
        lblAciklamaEtiket.Font = new Font("Segoe UI", 8.75F);
        lblAciklamaEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblAciklamaEtiket.Location = new Point(24, 245);
        lblAciklamaEtiket.Margin = new Padding(0, 0, 0, 2);
        lblAciklamaEtiket.Name = "lblAciklamaEtiket";
        lblAciklamaEtiket.Size = new Size(390, 18);
        lblAciklamaEtiket.TabIndex = 8;
        lblAciklamaEtiket.Text = "Açıklama (isteğe bağlı)";
        // 
        // txtAciklama
        // 
        txtAciklama.BorderStyle = BorderStyle.FixedSingle;
        txtAciklama.Location = new Point(24, 265);
        txtAciklama.Margin = new Padding(0, 0, 0, 8);
        txtAciklama.MaxLength = 300;
        txtAciklama.Multiline = true;
        txtAciklama.Name = "txtAciklama";
        txtAciklama.ScrollBars = ScrollBars.Vertical;
        txtAciklama.Size = new Size(390, 90);
        txtAciklama.TabIndex = 9;
        // 
        // lblHata
        // 
        lblHata.Font = new Font("Segoe UI", 8.75F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Location = new Point(24, 365);
        lblHata.Margin = new Padding(0, 2, 0, 6);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(390, 36);
        lblHata.TabIndex = 10;
        // 
        // pnlAlt
        // 
        pnlAlt.BackColor = Color.FromArgb(249, 250, 251);
        pnlAlt.Controls.Add(pnlButonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Location = new Point(0, 532);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(440, 58);
        pnlAlt.TabIndex = 1;
        // 
        // pnlButonlar
        // 
        pnlButonlar.Controls.Add(btnKaydet);
        pnlButonlar.Controls.Add(btnIptal);
        pnlButonlar.Dock = DockStyle.Fill;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Location = new Point(0, 0);
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(24, 8, 24, 8);
        pnlButonlar.Size = new Size(440, 58);
        pnlButonlar.TabIndex = 0;
        // 
        // btnKaydet
        // 
        btnKaydet.FlatStyle = FlatStyle.Flat;
        btnKaydet.Font = new Font("Segoe UI Semibold", 9.75F);
        btnKaydet.Location = new Point(272, 8);
        btnKaydet.Margin = new Padding(10, 0, 0, 0);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(120, 42);
        btnKaydet.TabIndex = 0;
        btnKaydet.Text = "Kaydet";
        btnKaydet.UseVisualStyleBackColor = false;
        // 
        // btnIptal
        // 
        btnIptal.FlatStyle = FlatStyle.Flat;
        btnIptal.Font = new Font("Segoe UI Semibold", 9.75F);
        btnIptal.Location = new Point(162, 8);
        btnIptal.Margin = new Padding(10, 0, 0, 0);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 42);
        btnIptal.Stil = ButonStili.Ikincil;
        btnIptal.TabIndex = 1;
        btnIptal.Text = "Vazgeç";
        btnIptal.UseVisualStyleBackColor = false;
        // 
        // UrunFormu
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(440, 590);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "UrunFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ürün";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
