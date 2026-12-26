#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class TeminatFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblKodEtiket;
    private TextBox txtKod;
    private Label lblAdEtiket;
    private TextBox txtAd;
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

        pnlAlanlar.AutoScroll = true;
        pnlAlanlar.BackColor = Color.White;
        pnlAlanlar.Controls.Add(lblBaslik);
        pnlAlanlar.Controls.Add(lblAlt);
        pnlAlanlar.Controls.Add(lblKodEtiket);
        pnlAlanlar.Controls.Add(txtKod);
        pnlAlanlar.Controls.Add(lblAdEtiket);
        pnlAlanlar.Controls.Add(txtAd);
        pnlAlanlar.Controls.Add(lblAciklamaEtiket);
        pnlAlanlar.Controls.Add(txtAciklama);
        pnlAlanlar.Controls.Add(lblHata);
        pnlAlanlar.Dock = DockStyle.Fill;
        pnlAlanlar.FlowDirection = FlowDirection.TopDown;
        pnlAlanlar.Name = "pnlAlanlar";
        pnlAlanlar.Padding = new Padding(24, 18, 24, 8);
        pnlAlanlar.WrapContents = false;

        lblBaslik.AutoSize = false;
        lblBaslik.Font = new Font("Segoe UI Semibold", 18F);
        lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblBaslik.Margin = new Padding(0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(390, 38);

        lblAlt.AutoSize = false;
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Margin = new Padding(0, 0, 0, 12);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(390, 20);
        lblAlt.Text = "Teminat tanımını düzenleyin.";

        lblKodEtiket.AutoSize = false;
        lblKodEtiket.Font = new Font("Segoe UI", 8.75F);
        lblKodEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblKodEtiket.Margin = new Padding(0, 0, 0, 2);
        lblKodEtiket.Name = "lblKodEtiket";
        lblKodEtiket.Size = new Size(390, 18);
        lblKodEtiket.Text = "Teminat Kodu";

        txtKod.BorderStyle = BorderStyle.FixedSingle;
        txtKod.Margin = new Padding(0, 0, 0, 8);
        txtKod.MaxLength = 20;
        txtKod.Name = "txtKod";
        txtKod.PlaceholderText = "ör. YATARAK";
        txtKod.Size = new Size(390, 28);

        lblAdEtiket.AutoSize = false;
        lblAdEtiket.Font = new Font("Segoe UI", 8.75F);
        lblAdEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblAdEtiket.Margin = new Padding(0, 0, 0, 2);
        lblAdEtiket.Name = "lblAdEtiket";
        lblAdEtiket.Size = new Size(390, 18);
        lblAdEtiket.Text = "Teminat Adı";

        txtAd.BorderStyle = BorderStyle.FixedSingle;
        txtAd.Margin = new Padding(0, 0, 0, 8);
        txtAd.MaxLength = 80;
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(390, 28);

        lblAciklamaEtiket.AutoSize = false;
        lblAciklamaEtiket.Font = new Font("Segoe UI", 8.75F);
        lblAciklamaEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblAciklamaEtiket.Margin = new Padding(0, 0, 0, 2);
        lblAciklamaEtiket.Name = "lblAciklamaEtiket";
        lblAciklamaEtiket.Size = new Size(390, 18);
        lblAciklamaEtiket.Text = "Açıklama (isteğe bağlı)";

        txtAciklama.BorderStyle = BorderStyle.FixedSingle;
        txtAciklama.Margin = new Padding(0, 0, 0, 8);
        txtAciklama.MaxLength = 300;
        txtAciklama.Multiline = true;
        txtAciklama.Name = "txtAciklama";
        txtAciklama.ScrollBars = ScrollBars.Vertical;
        txtAciklama.Size = new Size(390, 90);

        lblHata.AutoSize = false;
        lblHata.Font = new Font("Segoe UI", 8.75F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Margin = new Padding(0, 2, 0, 6);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(390, 36);

        pnlAlt.BackColor = Color.FromArgb(249, 250, 251);
        pnlAlt.Controls.Add(pnlButonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(440, 58);

        pnlButonlar.Dock = DockStyle.Fill;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Controls.Add(btnKaydet);
        pnlButonlar.Controls.Add(btnIptal);
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(24, 8, 24, 8);

        btnKaydet.Margin = new Padding(10, 0, 0, 0);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(120, 42);
        btnKaydet.Text = "Kaydet";

        btnIptal.Margin = new Padding(10, 0, 0, 0);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 42);
        btnIptal.Stil = ButonStili.Ikincil;
        btnIptal.Text = "Vazgeç";

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(440, 500);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "TeminatFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Teminat";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
