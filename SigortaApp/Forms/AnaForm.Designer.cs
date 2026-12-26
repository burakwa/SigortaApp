#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlSidebar;
    private Panel pnlLogo;
    private Label lblLogoAd;
    private Label lblLogoAlt;
    private FlowLayoutPanel pnlMenu;
    private Label lblGenel;
    private MenuButonu btnAnaSayfa;
    private MenuButonu btnMusteriler;
    private MenuButonu btnPoliceler;
    private MenuButonu btnHasarlar;
    private MenuButonu btnProvizyonlar;
    private MenuButonu btnHatirlatmalar;
    private MenuButonu btnRaporlar;
    private Label lblTanimlar;
    private MenuButonu btnUrunler;
    private MenuButonu btnTeminatlar;
    private MenuButonu btnTarifeler;
    private MenuButonu btnKurumlar;
    private Label lblSistem;
    private MenuButonu btnKullanicilar;
    private MenuButonu btnAyarlar;
    private Panel pnlSidebarKenar;
    private Panel pnlIcerik;
    private Panel pnlKullanici;
    private Panel pnlKullaniciCizgi;
    private Label lblKullaniciAd;
    private Label lblKullaniciRol;
    private FlowLayoutPanel pnlKullaniciButonlar;
    private YuvarlakButon btnParola;
    private YuvarlakButon btnCikis;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlSidebar = new Panel();
        pnlMenu = new FlowLayoutPanel();
        lblGenel = new Label();
        btnAnaSayfa = new MenuButonu();
        btnMusteriler = new MenuButonu();
        btnPoliceler = new MenuButonu();
        btnHasarlar = new MenuButonu();
        btnProvizyonlar = new MenuButonu();
        btnHatirlatmalar = new MenuButonu();
        btnRaporlar = new MenuButonu();
        lblTanimlar = new Label();
        btnUrunler = new MenuButonu();
        btnTeminatlar = new MenuButonu();
        btnTarifeler = new MenuButonu();
        btnKurumlar = new MenuButonu();
        lblSistem = new Label();
        btnKullanicilar = new MenuButonu();
        btnAyarlar = new MenuButonu();
        pnlLogo = new Panel();
        lblLogoAlt = new Label();
        lblLogoAd = new Label();
        pnlKullanici = new Panel();
        pnlKullaniciButonlar = new FlowLayoutPanel();
        btnParola = new YuvarlakButon();
        btnCikis = new YuvarlakButon();
        lblKullaniciRol = new Label();
        lblKullaniciAd = new Label();
        pnlKullaniciCizgi = new Panel();
        pnlSidebarKenar = new Panel();
        pnlIcerik = new Panel();
        pnlSidebar.SuspendLayout();
        pnlMenu.SuspendLayout();
        pnlLogo.SuspendLayout();
        pnlKullanici.SuspendLayout();
        pnlKullaniciButonlar.SuspendLayout();
        SuspendLayout();

        pnlSidebar.BackColor = Color.White;
        pnlSidebar.Controls.Add(pnlMenu);
        pnlSidebar.Controls.Add(pnlLogo);
        pnlSidebar.Controls.Add(pnlKullanici);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Location = new Point(0, 0);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new Size(236, 800);
        pnlSidebar.TabIndex = 0;

        pnlLogo.BackColor = Color.White;
        pnlLogo.Controls.Add(lblLogoAlt);
        pnlLogo.Controls.Add(lblLogoAd);
        pnlLogo.Dock = DockStyle.Top;
        pnlLogo.Location = new Point(0, 0);
        pnlLogo.Name = "pnlLogo";
        pnlLogo.Padding = new Padding(0, 16, 0, 0);
        pnlLogo.Size = new Size(236, 76);
        pnlLogo.TabIndex = 0;

        lblLogoAd.AutoSize = false;
        lblLogoAd.Dock = DockStyle.Top;
        lblLogoAd.Font = new Font("Segoe UI Semibold", 15.5F);
        lblLogoAd.ForeColor = Color.FromArgb(15, 23, 42);
        lblLogoAd.Location = new Point(0, 16);
        lblLogoAd.Name = "lblLogoAd";
        lblLogoAd.Padding = new Padding(22, 0, 0, 0);
        lblLogoAd.Size = new Size(236, 30);
        lblLogoAd.TabIndex = 0;
        lblLogoAd.Text = "SigortaApp";
        lblLogoAd.TextAlign = ContentAlignment.MiddleLeft;

        lblLogoAlt.AutoSize = false;
        lblLogoAlt.Dock = DockStyle.Top;
        lblLogoAlt.Font = new Font("Segoe UI", 8.25F);
        lblLogoAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblLogoAlt.Location = new Point(0, 46);
        lblLogoAlt.Name = "lblLogoAlt";
        lblLogoAlt.Padding = new Padding(22, 0, 0, 0);
        lblLogoAlt.Size = new Size(236, 20);
        lblLogoAlt.TabIndex = 1;
        lblLogoAlt.Text = "Sağlık Sigortası Yönetimi";

        pnlMenu.AutoScroll = true;
        pnlMenu.BackColor = Color.White;
        pnlMenu.Controls.Add(lblGenel);
        pnlMenu.Controls.Add(btnAnaSayfa);
        pnlMenu.Controls.Add(btnMusteriler);
        pnlMenu.Controls.Add(btnPoliceler);
        pnlMenu.Controls.Add(btnHasarlar);
        pnlMenu.Controls.Add(btnProvizyonlar);
        pnlMenu.Controls.Add(btnHatirlatmalar);
        pnlMenu.Controls.Add(btnRaporlar);
        pnlMenu.Controls.Add(lblTanimlar);
        pnlMenu.Controls.Add(btnUrunler);
        pnlMenu.Controls.Add(btnTeminatlar);
        pnlMenu.Controls.Add(btnTarifeler);
        pnlMenu.Controls.Add(btnKurumlar);
        pnlMenu.Controls.Add(lblSistem);
        pnlMenu.Controls.Add(btnKullanicilar);
        pnlMenu.Controls.Add(btnAyarlar);
        pnlMenu.Dock = DockStyle.Fill;
        pnlMenu.FlowDirection = FlowDirection.TopDown;
        pnlMenu.Location = new Point(0, 76);
        pnlMenu.Name = "pnlMenu";
        pnlMenu.Padding = new Padding(14, 4, 14, 8);
        pnlMenu.Size = new Size(236, 622);
        pnlMenu.TabIndex = 1;
        pnlMenu.WrapContents = false;

        lblGenel.AutoSize = false;
        lblGenel.Font = new Font("Segoe UI Semibold", 7.75F);
        lblGenel.ForeColor = Color.FromArgb(148, 163, 184);
        lblGenel.Margin = new Padding(0, 4, 0, 2);
        lblGenel.Name = "lblGenel";
        lblGenel.Padding = new Padding(10, 0, 0, 0);
        lblGenel.Size = new Size(196, 22);
        lblGenel.Text = "GENEL";
        lblGenel.TextAlign = ContentAlignment.BottomLeft;

        btnAnaSayfa.Ikon = "\uE80F";
        btnAnaSayfa.Margin = new Padding(0, 1, 0, 1);
        btnAnaSayfa.Name = "btnAnaSayfa";
        btnAnaSayfa.Size = new Size(196, 36);
        btnAnaSayfa.Text = "Ana Sayfa";

        btnMusteriler.Ikon = "\uE716";
        btnMusteriler.Margin = new Padding(0, 1, 0, 1);
        btnMusteriler.Name = "btnMusteriler";
        btnMusteriler.Size = new Size(196, 36);
        btnMusteriler.Text = "Müşteriler";

        btnPoliceler.Ikon = "\uE8A5";
        btnPoliceler.Margin = new Padding(0, 1, 0, 1);
        btnPoliceler.Name = "btnPoliceler";
        btnPoliceler.Size = new Size(196, 36);
        btnPoliceler.Text = "Poliçeler";

        btnHasarlar.Ikon = "\uE7BA";
        btnHasarlar.Margin = new Padding(0, 1, 0, 1);
        btnHasarlar.Name = "btnHasarlar";
        btnHasarlar.Size = new Size(196, 36);
        btnHasarlar.Text = "Hasarlar";

        btnProvizyonlar.Ikon = "\uE8FB";
        btnProvizyonlar.Margin = new Padding(0, 1, 0, 1);
        btnProvizyonlar.Name = "btnProvizyonlar";
        btnProvizyonlar.Size = new Size(196, 36);
        btnProvizyonlar.Text = "Provizyonlar";

        btnHatirlatmalar.Ikon = "\uEA8F";
        btnHatirlatmalar.Margin = new Padding(0, 1, 0, 1);
        btnHatirlatmalar.Name = "btnHatirlatmalar";
        btnHatirlatmalar.Size = new Size(196, 36);
        btnHatirlatmalar.Text = "Hatırlatmalar";

        btnRaporlar.Ikon = "\uE9D2";
        btnRaporlar.Margin = new Padding(0, 1, 0, 1);
        btnRaporlar.Name = "btnRaporlar";
        btnRaporlar.Size = new Size(196, 36);
        btnRaporlar.Text = "Raporlar";

        lblTanimlar.AutoSize = false;
        lblTanimlar.Font = new Font("Segoe UI Semibold", 7.75F);
        lblTanimlar.ForeColor = Color.FromArgb(148, 163, 184);
        lblTanimlar.Margin = new Padding(0, 10, 0, 2);
        lblTanimlar.Name = "lblTanimlar";
        lblTanimlar.Padding = new Padding(10, 0, 0, 0);
        lblTanimlar.Size = new Size(196, 22);
        lblTanimlar.Text = "TANIMLAR";
        lblTanimlar.TextAlign = ContentAlignment.BottomLeft;

        btnUrunler.Ikon = "\uE7B8";
        btnUrunler.Margin = new Padding(0, 1, 0, 1);
        btnUrunler.Name = "btnUrunler";
        btnUrunler.Size = new Size(196, 36);
        btnUrunler.Text = "Ürünler";

        btnTeminatlar.Ikon = "\uE73E";
        btnTeminatlar.Margin = new Padding(0, 1, 0, 1);
        btnTeminatlar.Name = "btnTeminatlar";
        btnTeminatlar.Size = new Size(196, 36);
        btnTeminatlar.Text = "Teminatlar";

        btnTarifeler.Ikon = "\uE8EF";
        btnTarifeler.Margin = new Padding(0, 1, 0, 1);
        btnTarifeler.Name = "btnTarifeler";
        btnTarifeler.Size = new Size(196, 36);
        btnTarifeler.Text = "Tarife & Vergiler";

        btnKurumlar.Ikon = "\uE7F1";
        btnKurumlar.Margin = new Padding(0, 1, 0, 1);
        btnKurumlar.Name = "btnKurumlar";
        btnKurumlar.Size = new Size(196, 36);
        btnKurumlar.Text = "Kurumlar";

        lblSistem.AutoSize = false;
        lblSistem.Font = new Font("Segoe UI Semibold", 7.75F);
        lblSistem.ForeColor = Color.FromArgb(148, 163, 184);
        lblSistem.Margin = new Padding(0, 10, 0, 2);
        lblSistem.Name = "lblSistem";
        lblSistem.Padding = new Padding(10, 0, 0, 0);
        lblSistem.Size = new Size(196, 22);
        lblSistem.Text = "SİSTEM";
        lblSistem.TextAlign = ContentAlignment.BottomLeft;

        btnKullanicilar.Ikon = "\uE77B";
        btnKullanicilar.Margin = new Padding(0, 1, 0, 1);
        btnKullanicilar.Name = "btnKullanicilar";
        btnKullanicilar.Size = new Size(196, 36);
        btnKullanicilar.Text = "Kullanıcılar";

        btnAyarlar.Ikon = "\uE713";
        btnAyarlar.Margin = new Padding(0, 1, 0, 1);
        btnAyarlar.Name = "btnAyarlar";
        btnAyarlar.Size = new Size(196, 36);
        btnAyarlar.Text = "Ayarlar";

        pnlKullanici.BackColor = Color.White;
        pnlKullanici.Controls.Add(pnlKullaniciButonlar);
        pnlKullanici.Controls.Add(lblKullaniciRol);
        pnlKullanici.Controls.Add(lblKullaniciAd);
        pnlKullanici.Controls.Add(pnlKullaniciCizgi);
        pnlKullanici.Dock = DockStyle.Bottom;
        pnlKullanici.Location = new Point(0, 698);
        pnlKullanici.Name = "pnlKullanici";
        pnlKullanici.Padding = new Padding(0, 0, 0, 6);
        pnlKullanici.Size = new Size(236, 102);
        pnlKullanici.TabIndex = 2;

        pnlKullaniciCizgi.BackColor = Color.FromArgb(226, 232, 240);
        pnlKullaniciCizgi.Dock = DockStyle.Top;
        pnlKullaniciCizgi.Location = new Point(0, 0);
        pnlKullaniciCizgi.Name = "pnlKullaniciCizgi";
        pnlKullaniciCizgi.Size = new Size(236, 1);

        lblKullaniciAd.AutoSize = false;
        lblKullaniciAd.Dock = DockStyle.Top;
        lblKullaniciAd.Font = new Font("Segoe UI Semibold", 9.25F);
        lblKullaniciAd.ForeColor = Color.FromArgb(15, 23, 42);
        lblKullaniciAd.Location = new Point(0, 1);
        lblKullaniciAd.Name = "lblKullaniciAd";
        lblKullaniciAd.Padding = new Padding(20, 8, 12, 0);
        lblKullaniciAd.Size = new Size(236, 28);
        lblKullaniciAd.Text = "Kullanıcı";
        lblKullaniciAd.TextAlign = ContentAlignment.MiddleLeft;

        lblKullaniciRol.AutoSize = false;
        lblKullaniciRol.Dock = DockStyle.Top;
        lblKullaniciRol.Font = new Font("Segoe UI", 8F);
        lblKullaniciRol.ForeColor = Color.FromArgb(100, 116, 139);
        lblKullaniciRol.Location = new Point(0, 29);
        lblKullaniciRol.Name = "lblKullaniciRol";
        lblKullaniciRol.Padding = new Padding(20, 0, 12, 0);
        lblKullaniciRol.Size = new Size(236, 18);
        lblKullaniciRol.Text = "Rol";
        lblKullaniciRol.TextAlign = ContentAlignment.MiddleLeft;

        pnlKullaniciButonlar.Dock = DockStyle.Bottom;
        pnlKullaniciButonlar.Controls.Add(btnParola);
        pnlKullaniciButonlar.Controls.Add(btnCikis);
        pnlKullaniciButonlar.FlowDirection = FlowDirection.LeftToRight;
        pnlKullaniciButonlar.Location = new Point(0, 50);
        pnlKullaniciButonlar.Name = "pnlKullaniciButonlar";
        pnlKullaniciButonlar.Padding = new Padding(14, 6, 14, 6);
        pnlKullaniciButonlar.Size = new Size(236, 46);
        pnlKullaniciButonlar.WrapContents = false;

        btnParola.Font = new Font("Segoe UI Semibold", 8.25F);
        btnParola.Margin = new Padding(0, 0, 8, 0);
        btnParola.Name = "btnParola";
        btnParola.Size = new Size(100, 32);
        btnParola.Stil = ButonStili.Ikincil;
        btnParola.Text = "Parola";

        btnCikis.Font = new Font("Segoe UI Semibold", 8.25F);
        btnCikis.Margin = new Padding(0);
        btnCikis.Name = "btnCikis";
        btnCikis.Size = new Size(100, 32);
        btnCikis.Stil = ButonStili.Tehlike;
        btnCikis.Text = "Çıkış";

        pnlSidebarKenar.BackColor = Color.FromArgb(226, 232, 240);
        pnlSidebarKenar.Dock = DockStyle.Left;
        pnlSidebarKenar.Location = new Point(236, 0);
        pnlSidebarKenar.Name = "pnlSidebarKenar";
        pnlSidebarKenar.Size = new Size(1, 800);
        pnlSidebarKenar.TabIndex = 1;

        pnlIcerik.BackColor = Color.FromArgb(248, 250, 252);
        pnlIcerik.Dock = DockStyle.Fill;
        pnlIcerik.Location = new Point(237, 0);
        pnlIcerik.Name = "pnlIcerik";
        pnlIcerik.Padding = new Padding(28, 22, 28, 18);
        pnlIcerik.Size = new Size(1043, 800);
        pnlIcerik.TabIndex = 2;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1280, 800);
        Controls.Add(pnlIcerik);
        Controls.Add(pnlSidebarKenar);
        Controls.Add(pnlSidebar);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(1180, 650);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "SigortaApp";
        pnlSidebar.ResumeLayout(false);
        pnlMenu.ResumeLayout(false);
        pnlLogo.ResumeLayout(false);
        pnlKullanici.ResumeLayout(false);
        pnlKullaniciButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
