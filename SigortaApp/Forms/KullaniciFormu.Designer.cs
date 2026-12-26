#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class KullaniciFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblKullaniciAdiEtiket;
    private TextBox txtKullaniciAdi;
    private Label lblAdSoyadEtiket;
    private TextBox txtAdSoyad;
    private Label lblRolEtiket;
    private ComboBox cmbRol;
    private CheckBox chkAktif;
    private Label lblParolaEtiket;
    private TextBox txtParola;
    private Label lblParolaTekrarEtiket;
    private TextBox txtParolaTekrar;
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
        lblKullaniciAdiEtiket = new Label();
        txtKullaniciAdi = new TextBox();
        lblAdSoyadEtiket = new Label();
        txtAdSoyad = new TextBox();
        lblRolEtiket = new Label();
        cmbRol = new ComboBox();
        chkAktif = new CheckBox();
        lblParolaEtiket = new Label();
        txtParola = new TextBox();
        lblParolaTekrarEtiket = new Label();
        txtParolaTekrar = new TextBox();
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
        pnlAlanlar.Controls.Add(lblKullaniciAdiEtiket);
        pnlAlanlar.Controls.Add(txtKullaniciAdi);
        pnlAlanlar.Controls.Add(lblAdSoyadEtiket);
        pnlAlanlar.Controls.Add(txtAdSoyad);
        pnlAlanlar.Controls.Add(lblRolEtiket);
        pnlAlanlar.Controls.Add(cmbRol);
        pnlAlanlar.Controls.Add(chkAktif);
        pnlAlanlar.Controls.Add(lblParolaEtiket);
        pnlAlanlar.Controls.Add(txtParola);
        pnlAlanlar.Controls.Add(lblParolaTekrarEtiket);
        pnlAlanlar.Controls.Add(txtParolaTekrar);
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

        lblKullaniciAdiEtiket.AutoSize = false;
        lblKullaniciAdiEtiket.Font = new Font("Segoe UI", 8.75F);
        lblKullaniciAdiEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblKullaniciAdiEtiket.Margin = new Padding(0, 0, 0, 2);
        lblKullaniciAdiEtiket.Name = "lblKullaniciAdiEtiket";
        lblKullaniciAdiEtiket.Size = new Size(410, 18);
        lblKullaniciAdiEtiket.Text = "Kullanıcı Adı";

        txtKullaniciAdi.BorderStyle = BorderStyle.FixedSingle;
        txtKullaniciAdi.Margin = new Padding(0, 0, 0, 8);
        txtKullaniciAdi.MaxLength = 30;
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        txtKullaniciAdi.PlaceholderText = "En az 3 karakter, boşluksuz";
        txtKullaniciAdi.Size = new Size(410, 28);

        lblAdSoyadEtiket.AutoSize = false;
        lblAdSoyadEtiket.Font = new Font("Segoe UI", 8.75F);
        lblAdSoyadEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblAdSoyadEtiket.Margin = new Padding(0, 0, 0, 2);
        lblAdSoyadEtiket.Name = "lblAdSoyadEtiket";
        lblAdSoyadEtiket.Size = new Size(410, 18);
        lblAdSoyadEtiket.Text = "Ad Soyad";

        txtAdSoyad.BorderStyle = BorderStyle.FixedSingle;
        txtAdSoyad.Margin = new Padding(0, 0, 0, 8);
        txtAdSoyad.MaxLength = 80;
        txtAdSoyad.Name = "txtAdSoyad";
        txtAdSoyad.Size = new Size(410, 28);

        lblRolEtiket.AutoSize = false;
        lblRolEtiket.Font = new Font("Segoe UI", 8.75F);
        lblRolEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblRolEtiket.Margin = new Padding(0, 0, 0, 2);
        lblRolEtiket.Name = "lblRolEtiket";
        lblRolEtiket.Size = new Size(410, 18);
        lblRolEtiket.Text = "Rol";

        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRol.Margin = new Padding(0, 0, 0, 8);
        cmbRol.Name = "cmbRol";
        cmbRol.Size = new Size(410, 28);

        chkAktif.AutoSize = true;
        chkAktif.ForeColor = Color.FromArgb(17, 24, 39);
        chkAktif.Margin = new Padding(0, 0, 0, 8);
        chkAktif.Name = "chkAktif";
        chkAktif.Text = "Kullanıcı aktif (panele giriş yapabilir)";

        lblParolaEtiket.AutoSize = false;
        lblParolaEtiket.Font = new Font("Segoe UI", 8.75F);
        lblParolaEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblParolaEtiket.Margin = new Padding(0, 0, 0, 2);
        lblParolaEtiket.Name = "lblParolaEtiket";
        lblParolaEtiket.Size = new Size(410, 18);
        lblParolaEtiket.Text = "Parola";

        txtParola.BorderStyle = BorderStyle.FixedSingle;
        txtParola.Margin = new Padding(0, 0, 0, 8);
        txtParola.MaxLength = 64;
        txtParola.Name = "txtParola";
        txtParola.PlaceholderText = "En az 4 karakter";
        txtParola.Size = new Size(410, 28);
        txtParola.UseSystemPasswordChar = true;

        lblParolaTekrarEtiket.AutoSize = false;
        lblParolaTekrarEtiket.Font = new Font("Segoe UI", 8.75F);
        lblParolaTekrarEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblParolaTekrarEtiket.Margin = new Padding(0, 0, 0, 2);
        lblParolaTekrarEtiket.Name = "lblParolaTekrarEtiket";
        lblParolaTekrarEtiket.Size = new Size(410, 18);
        lblParolaTekrarEtiket.Text = "Parola Tekrar";

        txtParolaTekrar.BorderStyle = BorderStyle.FixedSingle;
        txtParolaTekrar.Margin = new Padding(0, 0, 0, 8);
        txtParolaTekrar.MaxLength = 64;
        txtParolaTekrar.Name = "txtParolaTekrar";
        txtParolaTekrar.Size = new Size(410, 28);
        txtParolaTekrar.UseSystemPasswordChar = true;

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
        ClientSize = new Size(480, 640);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "KullaniciFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Kullanıcı";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
