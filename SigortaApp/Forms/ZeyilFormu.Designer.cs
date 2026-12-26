#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class ZeyilFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private KartPanel pnlOzet;
    private Label lblPoliceOzet;
    private Label lblTur;
    private ComboBox cmbTur;
    private Label lblYururluk;
    private DateTimePicker dtYururluk;
    private Label lblSecim;
    private ComboBox cmbSecim;
    private Label lblPrimFarki;
    private NumericUpDown numPrimFarki;
    private Label lblAciklama;
    private TextBox txtAciklama;
    private Label lblHata;
    private Panel pnlAlt;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnIptal;
    private YuvarlakButon btnKaydet;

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
        pnlOzet = new KartPanel();
        lblPoliceOzet = new Label();
        lblTur = new Label();
        cmbTur = new ComboBox();
        lblYururluk = new Label();
        dtYururluk = new DateTimePicker();
        lblSecim = new Label();
        cmbSecim = new ComboBox();
        lblPrimFarki = new Label();
        numPrimFarki = new NumericUpDown();
        lblAciklama = new Label();
        txtAciklama = new TextBox();
        lblHata = new Label();
        pnlAlt = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnIptal = new YuvarlakButon();
        btnKaydet = new YuvarlakButon();
        pnlAlanlar.SuspendLayout();
        pnlOzet.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPrimFarki).BeginInit();
        pnlAlt.SuspendLayout();
        pnlButonlar.SuspendLayout();
        SuspendLayout();
        // 
        // pnlAlanlar
        // 
        pnlAlanlar.AutoScroll = true;
        pnlAlanlar.Controls.Add(lblBaslik);
        pnlAlanlar.Controls.Add(lblAlt);
        pnlAlanlar.Controls.Add(pnlOzet);
        pnlAlanlar.Controls.Add(lblTur);
        pnlAlanlar.Controls.Add(cmbTur);
        pnlAlanlar.Controls.Add(lblYururluk);
        pnlAlanlar.Controls.Add(dtYururluk);
        pnlAlanlar.Controls.Add(lblSecim);
        pnlAlanlar.Controls.Add(cmbSecim);
        pnlAlanlar.Controls.Add(lblPrimFarki);
        pnlAlanlar.Controls.Add(numPrimFarki);
        pnlAlanlar.Controls.Add(lblAciklama);
        pnlAlanlar.Controls.Add(txtAciklama);
        pnlAlanlar.Controls.Add(lblHata);
        pnlAlanlar.Dock = DockStyle.Fill;
        pnlAlanlar.FlowDirection = FlowDirection.TopDown;
        pnlAlanlar.Location = new Point(24, 24);
        pnlAlanlar.Name = "pnlAlanlar";
        pnlAlanlar.Size = new Size(592, 588);
        pnlAlanlar.TabIndex = 0;
        pnlAlanlar.WrapContents = false;
        // 
        // lblBaslik
        // 
        lblBaslik.Font = new Font("Segoe UI Semibold", 16F);
        lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblBaslik.Location = new Point(0, 0);
        lblBaslik.Margin = new Padding(0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(592, 38);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Zeyil Ekle";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblAlt
        // 
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Location = new Point(0, 38);
        lblAlt.Margin = new Padding(0, 0, 0, 12);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(592, 22);
        lblAlt.TabIndex = 1;
        lblAlt.Text = "Poliçe dönemi içindeki değişikliği kaydeder.";
        lblAlt.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlOzet
        // 
        pnlOzet.BackColor = Color.White;
        pnlOzet.Controls.Add(lblPoliceOzet);
        pnlOzet.Location = new Point(0, 72);
        pnlOzet.Margin = new Padding(0, 0, 0, 12);
        pnlOzet.Name = "pnlOzet";
        pnlOzet.Padding = new Padding(6);
        pnlOzet.Size = new Size(592, 82);
        pnlOzet.TabIndex = 2;
        // 
        // lblPoliceOzet
        // 
        lblPoliceOzet.Dock = DockStyle.Fill;
        lblPoliceOzet.Font = new Font("Segoe UI", 9.75F);
        lblPoliceOzet.ForeColor = Color.FromArgb(51, 65, 85);
        lblPoliceOzet.Location = new Point(6, 6);
        lblPoliceOzet.Name = "lblPoliceOzet";
        lblPoliceOzet.Padding = new Padding(16, 12, 16, 12);
        lblPoliceOzet.Size = new Size(580, 70);
        lblPoliceOzet.TabIndex = 0;
        lblPoliceOzet.Text = "Poliçe bilgileri yükleniyor...";
        lblPoliceOzet.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTur
        // 
        lblTur.AutoSize = true;
        lblTur.Font = new Font("Segoe UI Semibold", 9.5F);
        lblTur.ForeColor = Color.FromArgb(51, 65, 85);
        lblTur.Location = new Point(0, 168);
        lblTur.Margin = new Padding(0, 2, 0, 4);
        lblTur.Name = "lblTur";
        lblTur.Size = new Size(67, 17);
        lblTur.TabIndex = 3;
        lblTur.Text = "Zeyil Türü";
        // 
        // cmbTur
        // 
        cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTur.Font = new Font("Segoe UI", 10F);
        cmbTur.FormattingEnabled = true;
        cmbTur.Items.AddRange(new object[] { "Teminat Ekleme", "Teminat Çıkarma", "Sigortalı Ekleme", "Sigortalı Çıkarma" });
        cmbTur.Location = new Point(0, 189);
        cmbTur.Margin = new Padding(0, 0, 0, 10);
        cmbTur.Name = "cmbTur";
        cmbTur.Size = new Size(592, 25);
        cmbTur.TabIndex = 4;
        // 
        // lblYururluk
        // 
        lblYururluk.AutoSize = true;
        lblYururluk.Font = new Font("Segoe UI Semibold", 9.5F);
        lblYururluk.ForeColor = Color.FromArgb(51, 65, 85);
        lblYururluk.Location = new Point(0, 228);
        lblYururluk.Margin = new Padding(0, 2, 0, 4);
        lblYururluk.Name = "lblYururluk";
        lblYururluk.Size = new Size(95, 17);
        lblYururluk.TabIndex = 5;
        lblYururluk.Text = "Yürürlük Tarihi";
        // 
        // dtYururluk
        // 
        dtYururluk.Font = new Font("Segoe UI", 10F);
        dtYururluk.Format = DateTimePickerFormat.Short;
        dtYururluk.Location = new Point(0, 249);
        dtYururluk.Margin = new Padding(0, 0, 0, 10);
        dtYururluk.Name = "dtYururluk";
        dtYururluk.Size = new Size(260, 25);
        dtYururluk.TabIndex = 6;
        // 
        // lblSecim
        // 
        lblSecim.AutoSize = true;
        lblSecim.Font = new Font("Segoe UI Semibold", 9.5F);
        lblSecim.ForeColor = Color.FromArgb(51, 65, 85);
        lblSecim.Location = new Point(0, 286);
        lblSecim.Margin = new Padding(0, 2, 0, 4);
        lblSecim.Name = "lblSecim";
        lblSecim.Size = new Size(119, 17);
        lblSecim.TabIndex = 7;
        lblSecim.Text = "Eklenecek Teminat";
        // 
        // cmbSecim
        // 
        cmbSecim.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSecim.Font = new Font("Segoe UI", 10F);
        cmbSecim.FormattingEnabled = true;
        cmbSecim.Location = new Point(0, 307);
        cmbSecim.Margin = new Padding(0, 0, 0, 10);
        cmbSecim.Name = "cmbSecim";
        cmbSecim.Size = new Size(592, 25);
        cmbSecim.TabIndex = 8;
        // 
        // lblPrimFarki
        // 
        lblPrimFarki.AutoSize = true;
        lblPrimFarki.Font = new Font("Segoe UI Semibold", 9.5F);
        lblPrimFarki.ForeColor = Color.FromArgb(51, 65, 85);
        lblPrimFarki.Location = new Point(0, 346);
        lblPrimFarki.Margin = new Padding(0, 2, 0, 4);
        lblPrimFarki.Name = "lblPrimFarki";
        lblPrimFarki.Size = new Size(263, 17);
        lblPrimFarki.TabIndex = 9;
        lblPrimFarki.Text = "Prim Farkı (₺)  ·  negatif düşüş, pozitif artış";
        // 
        // numPrimFarki
        // 
        numPrimFarki.DecimalPlaces = 2;
        numPrimFarki.Font = new Font("Segoe UI", 10F);
        numPrimFarki.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        numPrimFarki.Location = new Point(0, 367);
        numPrimFarki.Margin = new Padding(0, 0, 0, 10);
        numPrimFarki.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numPrimFarki.Minimum = new decimal(new int[] { 1000000, 0, 0, int.MinValue });
        numPrimFarki.Name = "numPrimFarki";
        numPrimFarki.Size = new Size(260, 25);
        numPrimFarki.TabIndex = 10;
        numPrimFarki.ThousandsSeparator = true;
        // 
        // lblAciklama
        // 
        lblAciklama.AutoSize = true;
        lblAciklama.Font = new Font("Segoe UI Semibold", 9.5F);
        lblAciklama.ForeColor = Color.FromArgb(51, 65, 85);
        lblAciklama.Location = new Point(0, 404);
        lblAciklama.Margin = new Padding(0, 2, 0, 4);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(120, 17);
        lblAciklama.TabIndex = 11;
        lblAciklama.Text = "Açıklama (zorunlu)";
        // 
        // txtAciklama
        // 
        txtAciklama.Font = new Font("Segoe UI", 10F);
        txtAciklama.Location = new Point(0, 425);
        txtAciklama.Margin = new Padding(0, 0, 0, 8);
        txtAciklama.MaxLength = 500;
        txtAciklama.Multiline = true;
        txtAciklama.Name = "txtAciklama";
        txtAciklama.ScrollBars = ScrollBars.Vertical;
        txtAciklama.Size = new Size(592, 70);
        txtAciklama.TabIndex = 12;
        // 
        // lblHata
        // 
        lblHata.Font = new Font("Segoe UI", 9F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Location = new Point(0, 503);
        lblHata.Margin = new Padding(0);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(592, 36);
        lblHata.TabIndex = 13;
        lblHata.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlAlt
        // 
        pnlAlt.BackColor = Color.FromArgb(245, 246, 248);
        pnlAlt.Controls.Add(pnlButonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Location = new Point(24, 612);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(592, 64);
        pnlAlt.TabIndex = 1;
        // 
        // pnlButonlar
        // 
        pnlButonlar.Controls.Add(btnIptal);
        pnlButonlar.Controls.Add(btnKaydet);
        pnlButonlar.Dock = DockStyle.Fill;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Location = new Point(0, 0);
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 12, 0, 10);
        pnlButonlar.Size = new Size(592, 64);
        pnlButonlar.TabIndex = 0;
        // 
        // btnIptal
        // 
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.FlatStyle = FlatStyle.Flat;
        btnIptal.Font = new Font("Segoe UI Semibold", 9.75F);
        btnIptal.Location = new Point(492, 12);
        btnIptal.Margin = new Padding(10, 0, 0, 0);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 42);
        btnIptal.Stil = ButonStili.Ikincil;
        btnIptal.TabIndex = 0;
        btnIptal.Text = "Vazgeç";
        btnIptal.UseVisualStyleBackColor = false;
        // 
        // btnKaydet
        // 
        btnKaydet.FlatStyle = FlatStyle.Flat;
        btnKaydet.Font = new Font("Segoe UI Semibold", 9.75F);
        btnKaydet.Location = new Point(342, 12);
        btnKaydet.Margin = new Padding(0);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(140, 42);
        btnKaydet.TabIndex = 1;
        btnKaydet.Text = "Zeyil Kaydet";
        btnKaydet.UseVisualStyleBackColor = false;
        // 
        // ZeyilFormu
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(245, 246, 248);
        CancelButton = btnIptal;
        ClientSize = new Size(640, 700);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        KeyPreview = true;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(600, 620);
        Name = "ZeyilFormu";
        Padding = new Padding(24);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Zeyil Ekle";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        pnlOzet.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numPrimFarki).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
