#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class MusteriFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblTcEtiket;
    private TextBox txtTc;
    private Label lblTc;
    private Label lblAdEtiket;
    private TextBox txtAd;
    private Label lblSoyadEtiket;
    private TextBox txtSoyad;
    private Label lblDogumEtiket;
    private DateTimePicker dtDogum;
    private Label lblTelefonEtiket;
    private TextBox txtTelefon;
    private Label lblEmailEtiket;
    private TextBox txtEmail;
    private Label lblAdresEtiket;
    private TextBox txtAdres;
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
        lblTcEtiket = new Label();
        txtTc = new TextBox();
        lblTc = new Label();
        lblAdEtiket = new Label();
        txtAd = new TextBox();
        lblSoyadEtiket = new Label();
        txtSoyad = new TextBox();
        lblDogumEtiket = new Label();
        dtDogum = new DateTimePicker();
        lblTelefonEtiket = new Label();
        txtTelefon = new TextBox();
        lblEmailEtiket = new Label();
        txtEmail = new TextBox();
        lblAdresEtiket = new Label();
        txtAdres = new TextBox();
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
        pnlAlanlar.Controls.Add(lblTcEtiket);
        pnlAlanlar.Controls.Add(txtTc);
        pnlAlanlar.Controls.Add(lblTc);
        pnlAlanlar.Controls.Add(lblAdEtiket);
        pnlAlanlar.Controls.Add(txtAd);
        pnlAlanlar.Controls.Add(lblSoyadEtiket);
        pnlAlanlar.Controls.Add(txtSoyad);
        pnlAlanlar.Controls.Add(lblDogumEtiket);
        pnlAlanlar.Controls.Add(dtDogum);
        pnlAlanlar.Controls.Add(lblTelefonEtiket);
        pnlAlanlar.Controls.Add(txtTelefon);
        pnlAlanlar.Controls.Add(lblEmailEtiket);
        pnlAlanlar.Controls.Add(txtEmail);
        pnlAlanlar.Controls.Add(lblAdresEtiket);
        pnlAlanlar.Controls.Add(txtAdres);
        pnlAlanlar.Controls.Add(lblHata);
        pnlAlanlar.Dock = DockStyle.Fill;
        pnlAlanlar.FlowDirection = FlowDirection.TopDown;
        pnlAlanlar.Location = new Point(0, 0);
        pnlAlanlar.Name = "pnlAlanlar";
        pnlAlanlar.Padding = new Padding(24, 18, 24, 8);
        pnlAlanlar.Size = new Size(480, 642);
        pnlAlanlar.TabIndex = 0;
        pnlAlanlar.WrapContents = false;

        lblBaslik.AutoSize = false;
        lblBaslik.Font = new Font("Segoe UI Semibold", 18F);
        lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblBaslik.Location = new Point(24, 18);
        lblBaslik.Margin = new Padding(0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(410, 38);
        lblBaslik.TabIndex = 0;

        lblAlt.AutoSize = false;
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Location = new Point(24, 56);
        lblAlt.Margin = new Padding(0, 0, 0, 12);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(410, 20);
        lblAlt.TabIndex = 1;

        lblTcEtiket.AutoSize = false;
        lblTcEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTcEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTcEtiket.Location = new Point(24, 88);
        lblTcEtiket.Margin = new Padding(0, 0, 0, 2);
        lblTcEtiket.Name = "lblTcEtiket";
        lblTcEtiket.Size = new Size(410, 18);
        lblTcEtiket.TabIndex = 2;
        lblTcEtiket.Text = "T.C. Kimlik No";

        txtTc.BorderStyle = BorderStyle.FixedSingle;
        txtTc.Location = new Point(24, 108);
        txtTc.Margin = new Padding(0, 0, 0, 8);
        txtTc.MaxLength = 11;
        txtTc.Name = "txtTc";
        txtTc.Size = new Size(410, 28);
        txtTc.TabIndex = 3;

        lblTc.AutoSize = false;
        lblTc.Font = new Font("Segoe UI", 8.75F);
        lblTc.ForeColor = Color.FromArgb(100, 116, 139);
        lblTc.Location = new Point(24, 144);
        lblTc.Margin = new Padding(0, 0, 0, 6);
        lblTc.Name = "lblTc";
        lblTc.Size = new Size(410, 18);
        lblTc.TabIndex = 4;

        lblAdEtiket.AutoSize = false;
        lblAdEtiket.Font = new Font("Segoe UI", 8.75F);
        lblAdEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblAdEtiket.Location = new Point(24, 168);
        lblAdEtiket.Margin = new Padding(0, 0, 0, 2);
        lblAdEtiket.Name = "lblAdEtiket";
        lblAdEtiket.Size = new Size(410, 18);
        lblAdEtiket.TabIndex = 5;
        lblAdEtiket.Text = "Ad";

        txtAd.BorderStyle = BorderStyle.FixedSingle;
        txtAd.Location = new Point(24, 188);
        txtAd.Margin = new Padding(0, 0, 0, 8);
        txtAd.MaxLength = 80;
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(410, 28);
        txtAd.TabIndex = 6;

        lblSoyadEtiket.AutoSize = false;
        lblSoyadEtiket.Font = new Font("Segoe UI", 8.75F);
        lblSoyadEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblSoyadEtiket.Location = new Point(24, 224);
        lblSoyadEtiket.Margin = new Padding(0, 0, 0, 2);
        lblSoyadEtiket.Name = "lblSoyadEtiket";
        lblSoyadEtiket.Size = new Size(410, 18);
        lblSoyadEtiket.TabIndex = 7;
        lblSoyadEtiket.Text = "Soyad";

        txtSoyad.BorderStyle = BorderStyle.FixedSingle;
        txtSoyad.Location = new Point(24, 244);
        txtSoyad.Margin = new Padding(0, 0, 0, 8);
        txtSoyad.MaxLength = 80;
        txtSoyad.Name = "txtSoyad";
        txtSoyad.Size = new Size(410, 28);
        txtSoyad.TabIndex = 8;

        lblDogumEtiket.AutoSize = false;
        lblDogumEtiket.Font = new Font("Segoe UI", 8.75F);
        lblDogumEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblDogumEtiket.Location = new Point(24, 280);
        lblDogumEtiket.Margin = new Padding(0, 0, 0, 2);
        lblDogumEtiket.Name = "lblDogumEtiket";
        lblDogumEtiket.Size = new Size(410, 18);
        lblDogumEtiket.TabIndex = 9;
        lblDogumEtiket.Text = "Doğum Tarihi";

        dtDogum.Format = DateTimePickerFormat.Short;
        dtDogum.Location = new Point(24, 300);
        dtDogum.Margin = new Padding(0, 0, 0, 8);
        dtDogum.MaxDate = new DateTime(2026, 12, 23, 0, 0, 0, 0);
        dtDogum.Name = "dtDogum";
        dtDogum.Size = new Size(410, 28);
        dtDogum.TabIndex = 10;
        dtDogum.Value = new DateTime(1990, 1, 1, 0, 0, 0, 0);

        lblTelefonEtiket.AutoSize = false;
        lblTelefonEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTelefonEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTelefonEtiket.Location = new Point(24, 336);
        lblTelefonEtiket.Margin = new Padding(0, 0, 0, 2);
        lblTelefonEtiket.Name = "lblTelefonEtiket";
        lblTelefonEtiket.Size = new Size(410, 18);
        lblTelefonEtiket.TabIndex = 11;
        lblTelefonEtiket.Text = "Telefon";

        txtTelefon.BorderStyle = BorderStyle.FixedSingle;
        txtTelefon.Location = new Point(24, 356);
        txtTelefon.Margin = new Padding(0, 0, 0, 8);
        txtTelefon.MaxLength = 15;
        txtTelefon.Name = "txtTelefon";
        txtTelefon.PlaceholderText = "5XX XXX XX XX";
        txtTelefon.Size = new Size(410, 28);
        txtTelefon.TabIndex = 12;

        lblEmailEtiket.AutoSize = false;
        lblEmailEtiket.Font = new Font("Segoe UI", 8.75F);
        lblEmailEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblEmailEtiket.Location = new Point(24, 392);
        lblEmailEtiket.Margin = new Padding(0, 0, 0, 2);
        lblEmailEtiket.Name = "lblEmailEtiket";
        lblEmailEtiket.Size = new Size(410, 18);
        lblEmailEtiket.TabIndex = 13;
        lblEmailEtiket.Text = "E-posta (isteğe bağlı)";

        txtEmail.BorderStyle = BorderStyle.FixedSingle;
        txtEmail.Location = new Point(24, 412);
        txtEmail.Margin = new Padding(0, 0, 0, 8);
        txtEmail.MaxLength = 120;
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(410, 28);
        txtEmail.TabIndex = 14;

        lblAdresEtiket.AutoSize = false;
        lblAdresEtiket.Font = new Font("Segoe UI", 8.75F);
        lblAdresEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblAdresEtiket.Location = new Point(24, 448);
        lblAdresEtiket.Margin = new Padding(0, 0, 0, 2);
        lblAdresEtiket.Name = "lblAdresEtiket";
        lblAdresEtiket.Size = new Size(410, 18);
        lblAdresEtiket.TabIndex = 15;
        lblAdresEtiket.Text = "Adres (isteğe bağlı)";

        txtAdres.BorderStyle = BorderStyle.FixedSingle;
        txtAdres.Location = new Point(24, 468);
        txtAdres.Margin = new Padding(0, 0, 0, 8);
        txtAdres.MaxLength = 300;
        txtAdres.Multiline = true;
        txtAdres.Name = "txtAdres";
        txtAdres.ScrollBars = ScrollBars.Vertical;
        txtAdres.Size = new Size(410, 64);
        txtAdres.TabIndex = 16;

        lblHata.AutoSize = false;
        lblHata.Font = new Font("Segoe UI", 8.75F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Location = new Point(24, 540);
        lblHata.Margin = new Padding(0, 2, 0, 6);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(410, 36);
        lblHata.TabIndex = 17;

        pnlAlt.BackColor = Color.FromArgb(249, 250, 251);
        pnlAlt.Controls.Add(pnlButonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Location = new Point(0, 642);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(480, 58);
        pnlAlt.TabIndex = 1;

        pnlButonlar.Dock = DockStyle.Fill;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Controls.Add(btnKaydet);
        pnlButonlar.Controls.Add(btnIptal);
        pnlButonlar.Location = new Point(0, 0);
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(24, 8, 24, 8);
        pnlButonlar.Size = new Size(480, 58);
        pnlButonlar.TabIndex = 0;

        btnKaydet.Location = new Point(336, 8);
        btnKaydet.Margin = new Padding(10, 0, 0, 0);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(120, 42);
        btnKaydet.TabIndex = 0;
        btnKaydet.Text = "Kaydet";

        btnIptal.Location = new Point(226, 8);
        btnIptal.Margin = new Padding(10, 0, 0, 0);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 42);
        btnIptal.Stil = ButonStili.Ikincil;
        btnIptal.TabIndex = 1;
        btnIptal.Text = "Vazgeç";

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(480, 700);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "MusteriFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Müşteri";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
