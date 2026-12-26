#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class LoginFormu
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlSol;
    private Label lblMarka;
    private Label lblSlogan;
    private Panel pnlCizgi;
    private Label lblOzellikler;
    private Label lblAltBilgi;
    private Panel pnlAyrac;
    private Panel pnlSag;
    private Label lblGirisBaslik;
    private Label lblGirisAlt;
    private Label lblKullaniciAdiEtiket;
    private GirdiKutusu txtKullaniciAdi;
    private Label lblParolaEtiket;
    private GirdiKutusu txtParola;
    private Label lblHata;
    private YuvarlakButon btnGiris;
    private YuvarlakButon btnKapat;
    private Label lblIpucu;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlSol = new Panel();
        lblMarka = new Label();
        lblSlogan = new Label();
        pnlCizgi = new Panel();
        lblOzellikler = new Label();
        lblAltBilgi = new Label();
        pnlAyrac = new Panel();
        pnlSag = new Panel();
        lblGirisBaslik = new Label();
        lblGirisAlt = new Label();
        lblKullaniciAdiEtiket = new Label();
        txtKullaniciAdi = new GirdiKutusu();
        lblParolaEtiket = new Label();
        txtParola = new GirdiKutusu();
        lblHata = new Label();
        btnGiris = new YuvarlakButon();
        btnKapat = new YuvarlakButon();
        lblIpucu = new Label();
        pnlSol.SuspendLayout();
        pnlSag.SuspendLayout();
        SuspendLayout();

        pnlSol.BackColor = Color.FromArgb(248, 250, 252);
        pnlSol.Controls.Add(lblMarka);
        pnlSol.Controls.Add(lblSlogan);
        pnlSol.Controls.Add(pnlCizgi);
        pnlSol.Controls.Add(lblOzellikler);
        pnlSol.Controls.Add(lblAltBilgi);
        pnlSol.Controls.Add(pnlAyrac);
        pnlSol.Dock = DockStyle.Left;
        pnlSol.Name = "pnlSol";
        pnlSol.Size = new Size(320, 520);

        lblMarka.AutoSize = true;
        lblMarka.Font = new Font("Segoe UI Semibold", 28F);
        lblMarka.ForeColor = Color.FromArgb(17, 24, 39);
        lblMarka.Location = new Point(36, 140);
        lblMarka.Name = "lblMarka";
        lblMarka.Text = "SigortaApp";

        lblSlogan.AutoSize = true;
        lblSlogan.Font = new Font("Segoe UI", 11F);
        lblSlogan.ForeColor = Color.FromArgb(100, 116, 139);
        lblSlogan.Location = new Point(38, 196);
        lblSlogan.Name = "lblSlogan";
        lblSlogan.Text = "Sağlık Sigortası Yönetim Paneli";

        pnlCizgi.BackColor = Color.FromArgb(37, 99, 235);
        pnlCizgi.Location = new Point(38, 238);
        pnlCizgi.Name = "pnlCizgi";
        pnlCizgi.Size = new Size(44, 3);

        lblOzellikler.AutoSize = true;
        lblOzellikler.Font = new Font("Segoe UI", 9.75F);
        lblOzellikler.ForeColor = Color.FromArgb(100, 116, 139);
        lblOzellikler.Location = new Point(38, 260);
        lblOzellikler.Name = "lblOzellikler";
        lblOzellikler.Text = "• Poliçe ve müşteri yönetimi\r\n• Hasar ve ödeme takibi\r\n• Raporlama ve dışa aktarma";

        lblAltBilgi.AutoSize = true;
        lblAltBilgi.Font = new Font("Segoe UI", 8.25F);
        lblAltBilgi.ForeColor = Color.FromArgb(148, 163, 184);
        lblAltBilgi.Location = new Point(38, 476);
        lblAltBilgi.Name = "lblAltBilgi";
        lblAltBilgi.Text = "© 2026 SigortaApp · v2026.3";

        pnlAyrac.BackColor = Color.FromArgb(226, 232, 240);
        pnlAyrac.Dock = DockStyle.Right;
        pnlAyrac.Name = "pnlAyrac";
        pnlAyrac.Size = new Size(1, 520);

        pnlSag.BackColor = Color.White;
        pnlSag.Controls.Add(lblGirisBaslik);
        pnlSag.Controls.Add(lblGirisAlt);
        pnlSag.Controls.Add(lblKullaniciAdiEtiket);
        pnlSag.Controls.Add(txtKullaniciAdi);
        pnlSag.Controls.Add(lblParolaEtiket);
        pnlSag.Controls.Add(txtParola);
        pnlSag.Controls.Add(lblHata);
        pnlSag.Controls.Add(btnGiris);
        pnlSag.Controls.Add(btnKapat);
        pnlSag.Controls.Add(lblIpucu);
        pnlSag.Dock = DockStyle.Fill;
        pnlSag.Name = "pnlSag";
        pnlSag.Size = new Size(500, 520);

        lblGirisBaslik.AutoSize = true;
        lblGirisBaslik.Font = new Font("Segoe UI Semibold", 20F);
        lblGirisBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblGirisBaslik.Location = new Point(76, 76);
        lblGirisBaslik.Name = "lblGirisBaslik";
        lblGirisBaslik.Text = "Tekrar hoş geldiniz";

        lblGirisAlt.AutoSize = true;
        lblGirisAlt.Font = new Font("Segoe UI", 9.75F);
        lblGirisAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblGirisAlt.Location = new Point(78, 122);
        lblGirisAlt.Name = "lblGirisAlt";
        lblGirisAlt.Text = "Devam etmek için hesabınızla giriş yapın.";

        lblKullaniciAdiEtiket.AutoSize = true;
        lblKullaniciAdiEtiket.Font = new Font("Segoe UI", 8.75F);
        lblKullaniciAdiEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblKullaniciAdiEtiket.Location = new Point(78, 176);
        lblKullaniciAdiEtiket.Name = "lblKullaniciAdiEtiket";
        lblKullaniciAdiEtiket.Text = "Kullanıcı Adı";

        txtKullaniciAdi.Ikon = "\uE77B";
        txtKullaniciAdi.Ipucu = "Kullanıcı adınız";
        txtKullaniciAdi.Location = new Point(76, 198);
        txtKullaniciAdi.MaksimumUzunluk = 50;
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        txtKullaniciAdi.Size = new Size(348, 46);
        txtKullaniciAdi.TabIndex = 0;

        lblParolaEtiket.AutoSize = true;
        lblParolaEtiket.Font = new Font("Segoe UI", 8.75F);
        lblParolaEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblParolaEtiket.Location = new Point(78, 260);
        lblParolaEtiket.Name = "lblParolaEtiket";
        lblParolaEtiket.Text = "Parola";

        txtParola.Ikon = "\uE72E";
        txtParola.Ipucu = "Parolanız";
        txtParola.Location = new Point(76, 282);
        txtParola.MaksimumUzunluk = 64;
        txtParola.Name = "txtParola";
        txtParola.ParolaMi = true;
        txtParola.Size = new Size(348, 46);
        txtParola.TabIndex = 1;

        lblHata.AutoSize = false;
        lblHata.Font = new Font("Segoe UI", 8.75F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Location = new Point(76, 336);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(348, 22);
        lblHata.Text = "";
        lblHata.TextAlign = ContentAlignment.MiddleLeft;

        btnGiris.Location = new Point(76, 362);
        btnGiris.Name = "btnGiris";
        btnGiris.Size = new Size(348, 44);
        btnGiris.TabIndex = 2;
        btnGiris.Text = "Giriş Yap";

        btnKapat.Location = new Point(76, 414);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(348, 40);
        btnKapat.Stil = ButonStili.Ikincil;
        btnKapat.TabIndex = 3;
        btnKapat.Text = "Uygulamadan Çık";

        lblIpucu.AutoSize = false;
        lblIpucu.Font = new Font("Segoe UI", 8.25F);
        lblIpucu.ForeColor = Color.FromArgb(148, 163, 184);
        lblIpucu.Location = new Point(76, 466);
        lblIpucu.Name = "lblIpucu";
        lblIpucu.Size = new Size(348, 20);
        lblIpucu.Text = "Varsayılan yönetici: admin / admin123";
        lblIpucu.TextAlign = ContentAlignment.MiddleCenter;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(820, 520);
        Controls.Add(pnlSag);
        Controls.Add(pnlSol);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginFormu";
        ShowInTaskbar = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "SigortaApp · Giriş";
        pnlSol.ResumeLayout(false);
        pnlSol.PerformLayout();
        pnlSag.ResumeLayout(false);
        pnlSag.PerformLayout();
        ResumeLayout(false);
    }
}
