#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class AyarlarSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private TableLayoutPanel tlpUst;
    private KartPanel kartHatirlatma;
    private Label lblHatirlatmaBaslik;
    private Label lblHatirlatmaAciklama;
    private Label lblGunEtiket;
    private NumericUpDown numHatirlatma;
    private Label lblHatirlatmaOrnek;
    private YuvarlakButon btnHatirlatmaKaydet;
    private Label lblHatirlatmaDurum;
    private KartPanel kartDemo;
    private Label lblDemoBaslik;
    private Label lblDemoAciklama;
    private Label lblDemoUyari;
    private YuvarlakButon btnDemoSifirla;
    private Label lblDemoSurum;
    private Label lblDemoDurum;
    private KartPanel kartVeriOzet;
    private Label lblVeriBaslik;
    private DataGridView gridSayilar;
    private DataGridViewTextBoxColumn colAlan;
    private DataGridViewTextBoxColumn colAdet;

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
        tlpUst = new TableLayoutPanel();
        kartHatirlatma = new KartPanel();
        lblHatirlatmaBaslik = new Label();
        lblHatirlatmaAciklama = new Label();
        lblGunEtiket = new Label();
        numHatirlatma = new NumericUpDown();
        lblHatirlatmaOrnek = new Label();
        btnHatirlatmaKaydet = new YuvarlakButon();
        lblHatirlatmaDurum = new Label();
        kartDemo = new KartPanel();
        lblDemoBaslik = new Label();
        lblDemoAciklama = new Label();
        lblDemoUyari = new Label();
        btnDemoSifirla = new YuvarlakButon();
        lblDemoSurum = new Label();
        lblDemoDurum = new Label();
        kartVeriOzet = new KartPanel();
        lblVeriBaslik = new Label();
        gridSayilar = new DataGridView();
        colAlan = new DataGridViewTextBoxColumn();
        colAdet = new DataGridViewTextBoxColumn();
        pnlBaslik.SuspendLayout();
        tlpUst.SuspendLayout();
        kartHatirlatma.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numHatirlatma).BeginInit();
        kartDemo.SuspendLayout();
        kartVeriOzet.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSayilar).BeginInit();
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
        lblAlt.Text = "Uygulama tercihlerini yönetin ve demo verisini sıfırlayın";

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Ayarlar";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        tlpUst.ColumnCount = 2;
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpUst.Controls.Add(kartHatirlatma, 0, 0);
        tlpUst.Controls.Add(kartDemo, 1, 0);
        tlpUst.Dock = DockStyle.Top;
        tlpUst.Name = "tlpUst";
        tlpUst.Padding = new Padding(0, 0, 0, 14);
        tlpUst.RowCount = 1;
        tlpUst.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpUst.Size = new Size(1100, 272);

        kartHatirlatma.BackColor = Color.White;
        kartHatirlatma.Controls.Add(lblHatirlatmaBaslik);
        kartHatirlatma.Controls.Add(lblHatirlatmaAciklama);
        kartHatirlatma.Controls.Add(lblGunEtiket);
        kartHatirlatma.Controls.Add(numHatirlatma);
        kartHatirlatma.Controls.Add(lblHatirlatmaOrnek);
        kartHatirlatma.Controls.Add(btnHatirlatmaKaydet);
        kartHatirlatma.Controls.Add(lblHatirlatmaDurum);
        kartHatirlatma.Dock = DockStyle.Fill;
        kartHatirlatma.Margin = new Padding(0, 0, 6, 0);
        kartHatirlatma.Name = "kartHatirlatma";
        kartHatirlatma.Size = new Size(544, 258);

        lblHatirlatmaBaslik.AutoSize = true;
        lblHatirlatmaBaslik.Font = new Font("Segoe UI Semibold", 11.5F);
        lblHatirlatmaBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblHatirlatmaBaslik.Location = new Point(20, 16);
        lblHatirlatmaBaslik.Name = "lblHatirlatmaBaslik";
        lblHatirlatmaBaslik.Text = "Yenileme Hatırlatma";

        lblHatirlatmaAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblHatirlatmaAciklama.AutoSize = false;
        lblHatirlatmaAciklama.Font = new Font("Segoe UI", 9F);
        lblHatirlatmaAciklama.ForeColor = Color.FromArgb(100, 116, 139);
        lblHatirlatmaAciklama.Location = new Point(20, 44);
        lblHatirlatmaAciklama.Name = "lblHatirlatmaAciklama";
        lblHatirlatmaAciklama.Size = new Size(504, 44);
        lblHatirlatmaAciklama.Text = "Poliçe bitişinden kaç gün önce Yenileme Takibi listesine gireceğini belirler (1 – 365 gün).";

        lblGunEtiket.AutoSize = true;
        lblGunEtiket.Font = new Font("Segoe UI Semibold", 8.75F);
        lblGunEtiket.ForeColor = Color.FromArgb(71, 85, 105);
        lblGunEtiket.Location = new Point(20, 96);
        lblGunEtiket.Name = "lblGunEtiket";
        lblGunEtiket.Text = "Hatırlatma süresi (gün)";

        numHatirlatma.Font = new Font("Segoe UI", 9.5F);
        numHatirlatma.Location = new Point(20, 118);
        numHatirlatma.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
        numHatirlatma.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numHatirlatma.Name = "numHatirlatma";
        numHatirlatma.Size = new Size(120, 26);
        numHatirlatma.Value = new decimal(new int[] { 30, 0, 0, 0 });

        lblHatirlatmaOrnek.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblHatirlatmaOrnek.AutoSize = false;
        lblHatirlatmaOrnek.Font = new Font("Segoe UI", 8.75F);
        lblHatirlatmaOrnek.ForeColor = Color.FromArgb(100, 116, 139);
        lblHatirlatmaOrnek.Location = new Point(152, 120);
        lblHatirlatmaOrnek.Name = "lblHatirlatmaOrnek";
        lblHatirlatmaOrnek.Size = new Size(372, 22);
        lblHatirlatmaOrnek.Text = "Bitişe 30 gün kala listelenir.";
        lblHatirlatmaOrnek.TextAlign = ContentAlignment.MiddleLeft;

        btnHatirlatmaKaydet.Location = new Point(20, 160);
        btnHatirlatmaKaydet.Name = "btnHatirlatmaKaydet";
        btnHatirlatmaKaydet.Size = new Size(124, 38);
        btnHatirlatmaKaydet.Text = "Kaydet";

        lblHatirlatmaDurum.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblHatirlatmaDurum.AutoSize = false;
        lblHatirlatmaDurum.Font = new Font("Segoe UI", 8.75F);
        lblHatirlatmaDurum.ForeColor = Color.FromArgb(22, 163, 74);
        lblHatirlatmaDurum.Location = new Point(20, 208);
        lblHatirlatmaDurum.Name = "lblHatirlatmaDurum";
        lblHatirlatmaDurum.Size = new Size(504, 24);
        lblHatirlatmaDurum.Text = "";
        lblHatirlatmaDurum.TextAlign = ContentAlignment.MiddleLeft;

        kartDemo.BackColor = Color.White;
        kartDemo.Controls.Add(lblDemoBaslik);
        kartDemo.Controls.Add(lblDemoAciklama);
        kartDemo.Controls.Add(lblDemoUyari);
        kartDemo.Controls.Add(btnDemoSifirla);
        kartDemo.Controls.Add(lblDemoSurum);
        kartDemo.Controls.Add(lblDemoDurum);
        kartDemo.Dock = DockStyle.Fill;
        kartDemo.Margin = new Padding(6, 0, 0, 0);
        kartDemo.Name = "kartDemo";
        kartDemo.Size = new Size(544, 258);

        lblDemoBaslik.AutoSize = true;
        lblDemoBaslik.Font = new Font("Segoe UI Semibold", 11.5F);
        lblDemoBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblDemoBaslik.Location = new Point(20, 16);
        lblDemoBaslik.Name = "lblDemoBaslik";
        lblDemoBaslik.Text = "Demo Verisi";

        lblDemoAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDemoAciklama.AutoSize = false;
        lblDemoAciklama.Font = new Font("Segoe UI", 9F);
        lblDemoAciklama.ForeColor = Color.FromArgb(100, 116, 139);
        lblDemoAciklama.Location = new Point(20, 44);
        lblDemoAciklama.Name = "lblDemoAciklama";
        lblDemoAciklama.Size = new Size(504, 44);
        lblDemoAciklama.Text = "Veritabanındaki tüm kayıtlar silinir; örnek müşteri, poliçe, hasar, ürün ve tanım verileri yeniden yüklenir.";

        lblDemoUyari.AutoSize = true;
        lblDemoUyari.Font = new Font("Segoe UI Semibold", 8.75F);
        lblDemoUyari.ForeColor = Color.FromArgb(217, 119, 6);
        lblDemoUyari.Location = new Point(20, 96);
        lblDemoUyari.Name = "lblDemoUyari";
        lblDemoUyari.Text = "Mevcut tüm verileriniz kalıcı olarak silinir.";

        btnDemoSifirla.Location = new Point(20, 130);
        btnDemoSifirla.Name = "btnDemoSifirla";
        btnDemoSifirla.Size = new Size(180, 38);
        btnDemoSifirla.Stil = ButonStili.Tehlike;
        btnDemoSifirla.Text = "Demo Verisini Sıfırla";

        lblDemoSurum.AutoSize = true;
        lblDemoSurum.Font = new Font("Segoe UI", 8.5F);
        lblDemoSurum.ForeColor = Color.FromArgb(100, 116, 139);
        lblDemoSurum.Location = new Point(20, 180);
        lblDemoSurum.Name = "lblDemoSurum";
        lblDemoSurum.Text = "Demo sürümü: 2026.3";

        lblDemoDurum.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDemoDurum.AutoSize = false;
        lblDemoDurum.Font = new Font("Segoe UI", 8.75F);
        lblDemoDurum.ForeColor = Color.FromArgb(100, 116, 139);
        lblDemoDurum.Location = new Point(20, 206);
        lblDemoDurum.Name = "lblDemoDurum";
        lblDemoDurum.Size = new Size(504, 34);
        lblDemoDurum.Text = "";

        kartVeriOzet.BackColor = Color.White;
        kartVeriOzet.Dock = DockStyle.Fill;
        kartVeriOzet.Name = "kartVeriOzet";
        kartVeriOzet.Controls.Add(gridSayilar);
        kartVeriOzet.Controls.Add(lblVeriBaslik);

        lblVeriBaslik.AutoSize = false;
        lblVeriBaslik.Dock = DockStyle.Top;
        lblVeriBaslik.Font = new Font("Segoe UI Semibold", 11.5F);
        lblVeriBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblVeriBaslik.Name = "lblVeriBaslik";
        lblVeriBaslik.Padding = new Padding(12, 0, 0, 0);
        lblVeriBaslik.Size = new Size(1100, 42);
        lblVeriBaslik.Text = "Kayıt Özeti";
        lblVeriBaslik.TextAlign = ContentAlignment.MiddleLeft;

        gridSayilar.AutoGenerateColumns = false;
        gridSayilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridSayilar.Columns.AddRange(new DataGridViewColumn[] { colAlan, colAdet });
        gridSayilar.Dock = DockStyle.Fill;
        gridSayilar.Name = "gridSayilar";

        colAlan.DataPropertyName = "Alan";
        colAlan.FillWeight = 65F;
        colAlan.HeaderText = "VERİ TÜRÜ";
        colAlan.Name = "colAlan";

        colAdet.DataPropertyName = "Adet";
        colAdet.FillWeight = 35F;
        colAdet.HeaderText = "ADET";
        colAdet.Name = "colAdet";

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(kartVeriOzet);
        Controls.Add(tlpUst);
        Controls.Add(pnlBaslik);
        Name = "AyarlarSayfasi";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        tlpUst.ResumeLayout(false);
        kartHatirlatma.ResumeLayout(false);
        kartHatirlatma.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numHatirlatma).EndInit();
        kartDemo.ResumeLayout(false);
        kartDemo.PerformLayout();
        kartVeriOzet.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSayilar).EndInit();
        ResumeLayout(false);
    }
}
