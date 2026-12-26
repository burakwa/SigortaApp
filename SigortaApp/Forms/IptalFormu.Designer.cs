#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class IptalFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private KartPanel pnlOzet;
    private Label lblPoliceOzet;
    private Label lblIptalTarihi;
    private DateTimePicker dtIptal;
    private Label lblYontem;
    private ComboBox cmbYontem;
    private Label lblNeden;
    private TextBox txtNeden;
    private KartPanel pnlSonuc;
    private Label lblHesapBaslik;
    private Label lblHesapAciklama;
    private Label lblBrutPrim;
    private Label lblBrutDeger;
    private Label lblKazanilan;
    private Label lblKazanilanDeger;
    private Label lblIade;
    private Label lblIadeDeger;
    private Label lblHata;
    private Panel pnlAlt;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnIptal;
    private YuvarlakButon btnOnayla;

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
        lblIptalTarihi = new Label();
        dtIptal = new DateTimePicker();
        lblYontem = new Label();
        cmbYontem = new ComboBox();
        lblNeden = new Label();
        txtNeden = new TextBox();
        pnlSonuc = new KartPanel();
        lblHesapBaslik = new Label();
        lblHesapAciklama = new Label();
        lblBrutPrim = new Label();
        lblBrutDeger = new Label();
        lblKazanilan = new Label();
        lblKazanilanDeger = new Label();
        lblIade = new Label();
        lblIadeDeger = new Label();
        lblHata = new Label();
        pnlAlt = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnIptal = new YuvarlakButon();
        btnOnayla = new YuvarlakButon();
        pnlAlanlar.SuspendLayout();
        pnlOzet.SuspendLayout();
        pnlSonuc.SuspendLayout();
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
        pnlAlanlar.Controls.Add(lblIptalTarihi);
        pnlAlanlar.Controls.Add(dtIptal);
        pnlAlanlar.Controls.Add(lblYontem);
        pnlAlanlar.Controls.Add(cmbYontem);
        pnlAlanlar.Controls.Add(lblNeden);
        pnlAlanlar.Controls.Add(txtNeden);
        pnlAlanlar.Controls.Add(pnlSonuc);
        pnlAlanlar.Controls.Add(lblHata);
        pnlAlanlar.Dock = DockStyle.Fill;
        pnlAlanlar.FlowDirection = FlowDirection.TopDown;
        pnlAlanlar.Location = new Point(24, 24);
        pnlAlanlar.Name = "pnlAlanlar";
        pnlAlanlar.Size = new Size(592, 608);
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
        lblBaslik.Text = "Poliçeyi İptal Et";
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
        lblAlt.Text = "İptal tarihi ve yöntemini seçin; iade tutarı anında hesaplanır.";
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
        // lblIptalTarihi
        // 
        lblIptalTarihi.AutoSize = true;
        lblIptalTarihi.Font = new Font("Segoe UI Semibold", 9.5F);
        lblIptalTarihi.ForeColor = Color.FromArgb(51, 65, 85);
        lblIptalTarihi.Location = new Point(0, 168);
        lblIptalTarihi.Margin = new Padding(0, 2, 0, 4);
        lblIptalTarihi.Name = "lblIptalTarihi";
        lblIptalTarihi.Size = new Size(71, 17);
        lblIptalTarihi.TabIndex = 3;
        lblIptalTarihi.Text = "İptal Tarihi";
        // 
        // dtIptal
        // 
        dtIptal.Font = new Font("Segoe UI", 10F);
        dtIptal.Format = DateTimePickerFormat.Short;
        dtIptal.Location = new Point(0, 189);
        dtIptal.Margin = new Padding(0, 0, 0, 10);
        dtIptal.Name = "dtIptal";
        dtIptal.Size = new Size(260, 25);
        dtIptal.TabIndex = 4;
        // 
        // lblYontem
        // 
        lblYontem.AutoSize = true;
        lblYontem.Font = new Font("Segoe UI Semibold", 9.5F);
        lblYontem.ForeColor = Color.FromArgb(51, 65, 85);
        lblYontem.Location = new Point(0, 226);
        lblYontem.Margin = new Padding(0, 2, 0, 4);
        lblYontem.Name = "lblYontem";
        lblYontem.Size = new Size(129, 17);
        lblYontem.TabIndex = 5;
        lblYontem.Text = "Hesaplama Yöntemi";
        // 
        // cmbYontem
        // 
        cmbYontem.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbYontem.Font = new Font("Segoe UI", 10F);
        cmbYontem.FormattingEnabled = true;
        cmbYontem.Items.AddRange(new object[] { "Gün Esaslı", "Kısa Dönem Tarifesi" });
        cmbYontem.Location = new Point(0, 247);
        cmbYontem.Margin = new Padding(0, 0, 0, 10);
        cmbYontem.Name = "cmbYontem";
        cmbYontem.Size = new Size(260, 25);
        cmbYontem.TabIndex = 6;
        // 
        // lblNeden
        // 
        lblNeden.AutoSize = true;
        lblNeden.Font = new Font("Segoe UI Semibold", 9.5F);
        lblNeden.ForeColor = Color.FromArgb(51, 65, 85);
        lblNeden.Location = new Point(0, 286);
        lblNeden.Margin = new Padding(0, 2, 0, 4);
        lblNeden.Name = "lblNeden";
        lblNeden.Size = new Size(163, 17);
        lblNeden.TabIndex = 7;
        lblNeden.Text = "İptal Nedeni (isteğe bağlı)";
        // 
        // txtNeden
        // 
        txtNeden.Font = new Font("Segoe UI", 10F);
        txtNeden.Location = new Point(0, 307);
        txtNeden.Margin = new Padding(0, 0, 0, 12);
        txtNeden.MaxLength = 250;
        txtNeden.Multiline = true;
        txtNeden.Name = "txtNeden";
        txtNeden.ScrollBars = ScrollBars.Vertical;
        txtNeden.Size = new Size(592, 58);
        txtNeden.TabIndex = 8;
        // 
        // pnlSonuc
        // 
        pnlSonuc.BackColor = Color.White;
        pnlSonuc.Controls.Add(lblHesapBaslik);
        pnlSonuc.Controls.Add(lblHesapAciklama);
        pnlSonuc.Controls.Add(lblBrutPrim);
        pnlSonuc.Controls.Add(lblBrutDeger);
        pnlSonuc.Controls.Add(lblKazanilan);
        pnlSonuc.Controls.Add(lblKazanilanDeger);
        pnlSonuc.Controls.Add(lblIade);
        pnlSonuc.Controls.Add(lblIadeDeger);
        pnlSonuc.Location = new Point(0, 377);
        pnlSonuc.Margin = new Padding(0, 0, 0, 4);
        pnlSonuc.Name = "pnlSonuc";
        pnlSonuc.Padding = new Padding(6);
        pnlSonuc.Size = new Size(592, 158);
        pnlSonuc.TabIndex = 9;
        // 
        // lblHesapBaslik
        // 
        lblHesapBaslik.AutoSize = true;
        lblHesapBaslik.Font = new Font("Segoe UI Semibold", 8.75F);
        lblHesapBaslik.ForeColor = Color.FromArgb(100, 116, 139);
        lblHesapBaslik.Location = new Point(16, 12);
        lblHesapBaslik.Name = "lblHesapBaslik";
        lblHesapBaslik.Size = new Size(80, 15);
        lblHesapBaslik.TabIndex = 0;
        lblHesapBaslik.Text = "HESAP ÖZETİ";
        // 
        // lblHesapAciklama
        // 
        lblHesapAciklama.Font = new Font("Segoe UI", 9F);
        lblHesapAciklama.ForeColor = Color.FromArgb(100, 116, 139);
        lblHesapAciklama.Location = new Point(16, 34);
        lblHesapAciklama.Name = "lblHesapAciklama";
        lblHesapAciklama.Size = new Size(560, 22);
        lblHesapAciklama.TabIndex = 1;
        lblHesapAciklama.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblBrutPrim
        // 
        lblBrutPrim.AutoSize = true;
        lblBrutPrim.Font = new Font("Segoe UI", 9.5F);
        lblBrutPrim.ForeColor = Color.FromArgb(100, 116, 139);
        lblBrutPrim.Location = new Point(16, 64);
        lblBrutPrim.Name = "lblBrutPrim";
        lblBrutPrim.Size = new Size(62, 17);
        lblBrutPrim.TabIndex = 2;
        lblBrutPrim.Text = "Brüt prim";
        // 
        // lblBrutDeger
        // 
        lblBrutDeger.Font = new Font("Segoe UI", 9.75F);
        lblBrutDeger.ForeColor = Color.FromArgb(51, 65, 85);
        lblBrutDeger.Location = new Point(344, 60);
        lblBrutDeger.Name = "lblBrutDeger";
        lblBrutDeger.Size = new Size(232, 24);
        lblBrutDeger.TabIndex = 3;
        lblBrutDeger.Text = "—";
        lblBrutDeger.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblKazanilan
        // 
        lblKazanilan.AutoSize = true;
        lblKazanilan.Font = new Font("Segoe UI", 9.5F);
        lblKazanilan.ForeColor = Color.FromArgb(100, 116, 139);
        lblKazanilan.Location = new Point(16, 90);
        lblKazanilan.Name = "lblKazanilan";
        lblKazanilan.Size = new Size(94, 17);
        lblKazanilan.TabIndex = 4;
        lblKazanilan.Text = "Kazanılan prim";
        // 
        // lblKazanilanDeger
        // 
        lblKazanilanDeger.Font = new Font("Segoe UI", 9.75F);
        lblKazanilanDeger.ForeColor = Color.FromArgb(51, 65, 85);
        lblKazanilanDeger.Location = new Point(344, 86);
        lblKazanilanDeger.Name = "lblKazanilanDeger";
        lblKazanilanDeger.Size = new Size(232, 24);
        lblKazanilanDeger.TabIndex = 5;
        lblKazanilanDeger.Text = "—";
        lblKazanilanDeger.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblIade
        // 
        lblIade.AutoSize = true;
        lblIade.Font = new Font("Segoe UI Semibold", 10.5F);
        lblIade.ForeColor = Color.FromArgb(17, 24, 39);
        lblIade.Location = new Point(16, 118);
        lblIade.Name = "lblIade";
        lblIade.Size = new Size(73, 19);
        lblIade.TabIndex = 6;
        lblIade.Text = "İade tutarı";
        // 
        // lblIadeDeger
        // 
        lblIadeDeger.Font = new Font("Segoe UI Semibold", 13F);
        lblIadeDeger.ForeColor = Color.FromArgb(37, 99, 235);
        lblIadeDeger.Location = new Point(344, 112);
        lblIadeDeger.Name = "lblIadeDeger";
        lblIadeDeger.Size = new Size(232, 30);
        lblIadeDeger.TabIndex = 7;
        lblIadeDeger.Text = "—";
        lblIadeDeger.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblHata
        // 
        lblHata.Font = new Font("Segoe UI", 9F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Location = new Point(0, 541);
        lblHata.Margin = new Padding(0, 2, 0, 0);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(592, 40);
        lblHata.TabIndex = 10;
        lblHata.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlAlt
        // 
        pnlAlt.BackColor = Color.FromArgb(245, 246, 248);
        pnlAlt.Controls.Add(pnlButonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Location = new Point(24, 632);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(592, 64);
        pnlAlt.TabIndex = 1;
        // 
        // pnlButonlar
        // 
        pnlButonlar.Controls.Add(btnIptal);
        pnlButonlar.Controls.Add(btnOnayla);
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
        // btnOnayla
        // 
        btnOnayla.Enabled = false;
        btnOnayla.FlatStyle = FlatStyle.Flat;
        btnOnayla.Font = new Font("Segoe UI Semibold", 9.75F);
        btnOnayla.Location = new Point(322, 12);
        btnOnayla.Margin = new Padding(0);
        btnOnayla.Name = "btnOnayla";
        btnOnayla.Size = new Size(160, 42);
        btnOnayla.Stil = ButonStili.Tehlike;
        btnOnayla.TabIndex = 1;
        btnOnayla.Text = "Poliçeyi İptal Et";
        btnOnayla.UseVisualStyleBackColor = false;
        // 
        // IptalFormu
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(245, 246, 248);
        CancelButton = btnIptal;
        ClientSize = new Size(640, 720);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        KeyPreview = true;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(600, 640);
        Name = "IptalFormu";
        Padding = new Padding(24);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Poliçe İptali";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        pnlOzet.ResumeLayout(false);
        pnlSonuc.ResumeLayout(false);
        pnlSonuc.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
