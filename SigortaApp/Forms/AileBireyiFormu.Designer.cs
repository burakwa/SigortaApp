#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class AileBireyiFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblYakinlikEtiket;
    private ComboBox cmbYakinlik;
    private Label lblTcEtiket;
    private TextBox txtTc;
    private Label lblTc;
    private Label lblAdEtiket;
    private TextBox txtAd;
    private Label lblSoyadEtiket;
    private TextBox txtSoyad;
    private Label lblDogumEtiket;
    private DateTimePicker dtDogum;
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
        lblYakinlikEtiket = new Label();
        cmbYakinlik = new ComboBox();
        lblTcEtiket = new Label();
        txtTc = new TextBox();
        lblTc = new Label();
        lblAdEtiket = new Label();
        txtAd = new TextBox();
        lblSoyadEtiket = new Label();
        txtSoyad = new TextBox();
        lblDogumEtiket = new Label();
        dtDogum = new DateTimePicker();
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
        pnlAlanlar.Controls.Add(lblYakinlikEtiket);
        pnlAlanlar.Controls.Add(cmbYakinlik);
        pnlAlanlar.Controls.Add(lblTcEtiket);
        pnlAlanlar.Controls.Add(txtTc);
        pnlAlanlar.Controls.Add(lblTc);
        pnlAlanlar.Controls.Add(lblAdEtiket);
        pnlAlanlar.Controls.Add(txtAd);
        pnlAlanlar.Controls.Add(lblSoyadEtiket);
        pnlAlanlar.Controls.Add(txtSoyad);
        pnlAlanlar.Controls.Add(lblDogumEtiket);
        pnlAlanlar.Controls.Add(dtDogum);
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
        lblBaslik.Size = new Size(410, 38);

        lblAlt.AutoSize = false;
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Margin = new Padding(0, 0, 0, 12);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(410, 20);
        lblAlt.Text = "Poliçeye eklenecek aile bireyinin bilgilerini girin.";

        lblYakinlikEtiket.AutoSize = false;
        lblYakinlikEtiket.Font = new Font("Segoe UI", 8.75F);
        lblYakinlikEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblYakinlikEtiket.Margin = new Padding(0, 0, 0, 2);
        lblYakinlikEtiket.Name = "lblYakinlikEtiket";
        lblYakinlikEtiket.Size = new Size(410, 18);
        lblYakinlikEtiket.Text = "Yakınlık";

        cmbYakinlik.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbYakinlik.Items.AddRange(new object[] { "Eş", "Çocuk", "Anne", "Baba", "Diğer" });
        cmbYakinlik.Margin = new Padding(0, 0, 0, 8);
        cmbYakinlik.Name = "cmbYakinlik";
        cmbYakinlik.Size = new Size(410, 28);

        lblTcEtiket.AutoSize = false;
        lblTcEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTcEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTcEtiket.Margin = new Padding(0, 0, 0, 2);
        lblTcEtiket.Name = "lblTcEtiket";
        lblTcEtiket.Size = new Size(410, 18);
        lblTcEtiket.Text = "T.C. Kimlik No";

        txtTc.BorderStyle = BorderStyle.FixedSingle;
        txtTc.Margin = new Padding(0, 0, 0, 8);
        txtTc.MaxLength = 11;
        txtTc.Name = "txtTc";
        txtTc.Size = new Size(410, 28);

        lblTc.AutoSize = false;
        lblTc.Font = new Font("Segoe UI", 8.75F);
        lblTc.ForeColor = Color.FromArgb(100, 116, 139);
        lblTc.Margin = new Padding(0, 0, 0, 6);
        lblTc.Name = "lblTc";
        lblTc.Size = new Size(410, 18);

        lblAdEtiket.AutoSize = false;
        lblAdEtiket.Font = new Font("Segoe UI", 8.75F);
        lblAdEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblAdEtiket.Margin = new Padding(0, 0, 0, 2);
        lblAdEtiket.Name = "lblAdEtiket";
        lblAdEtiket.Size = new Size(410, 18);
        lblAdEtiket.Text = "Ad";

        txtAd.BorderStyle = BorderStyle.FixedSingle;
        txtAd.Margin = new Padding(0, 0, 0, 8);
        txtAd.MaxLength = 80;
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(410, 28);

        lblSoyadEtiket.AutoSize = false;
        lblSoyadEtiket.Font = new Font("Segoe UI", 8.75F);
        lblSoyadEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblSoyadEtiket.Margin = new Padding(0, 0, 0, 2);
        lblSoyadEtiket.Name = "lblSoyadEtiket";
        lblSoyadEtiket.Size = new Size(410, 18);
        lblSoyadEtiket.Text = "Soyad";

        txtSoyad.BorderStyle = BorderStyle.FixedSingle;
        txtSoyad.Margin = new Padding(0, 0, 0, 8);
        txtSoyad.MaxLength = 80;
        txtSoyad.Name = "txtSoyad";
        txtSoyad.Size = new Size(410, 28);

        lblDogumEtiket.AutoSize = false;
        lblDogumEtiket.Font = new Font("Segoe UI", 8.75F);
        lblDogumEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblDogumEtiket.Margin = new Padding(0, 0, 0, 2);
        lblDogumEtiket.Name = "lblDogumEtiket";
        lblDogumEtiket.Size = new Size(410, 18);
        lblDogumEtiket.Text = "Doğum Tarihi";

        dtDogum.Format = DateTimePickerFormat.Short;
        dtDogum.Margin = new Padding(0, 0, 0, 8);
        dtDogum.Name = "dtDogum";
        dtDogum.Size = new Size(410, 28);
        dtDogum.Value = new DateTime(2000, 1, 1, 0, 0, 0, 0);

        lblHata.AutoSize = false;
        lblHata.Font = new Font("Segoe UI", 8.75F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Margin = new Padding(0, 2, 0, 6);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(410, 36);

        pnlAlt.BackColor = Color.FromArgb(249, 250, 251);
        pnlAlt.Controls.Add(pnlButonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(480, 58);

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
        ClientSize = new Size(480, 560);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AileBireyiFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Aile Bireyi";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
