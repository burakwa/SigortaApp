#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class ParolaDegistirFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblMevcutEtiket;
    private TextBox txtMevcut;
    private Label lblYeniEtiket;
    private TextBox txtYeni;
    private Label lblYeniTekrarEtiket;
    private TextBox txtYeniTekrar;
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
        lblMevcutEtiket = new Label();
        txtMevcut = new TextBox();
        lblYeniEtiket = new Label();
        txtYeni = new TextBox();
        lblYeniTekrarEtiket = new Label();
        txtYeniTekrar = new TextBox();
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
        pnlAlanlar.Controls.Add(lblMevcutEtiket);
        pnlAlanlar.Controls.Add(txtMevcut);
        pnlAlanlar.Controls.Add(lblYeniEtiket);
        pnlAlanlar.Controls.Add(txtYeni);
        pnlAlanlar.Controls.Add(lblYeniTekrarEtiket);
        pnlAlanlar.Controls.Add(txtYeniTekrar);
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
        lblBaslik.Size = new Size(400, 38);
        lblBaslik.Text = "Parola Değiştir";

        lblAlt.AutoSize = false;
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Margin = new Padding(0, 0, 0, 12);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(400, 20);
        lblAlt.Text = "Hesabınızın parolasını güncelleyin.";

        lblMevcutEtiket.AutoSize = false;
        lblMevcutEtiket.Font = new Font("Segoe UI", 8.75F);
        lblMevcutEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblMevcutEtiket.Margin = new Padding(0, 0, 0, 2);
        lblMevcutEtiket.Name = "lblMevcutEtiket";
        lblMevcutEtiket.Size = new Size(400, 18);
        lblMevcutEtiket.Text = "Mevcut Parola";

        txtMevcut.BorderStyle = BorderStyle.FixedSingle;
        txtMevcut.Margin = new Padding(0, 0, 0, 8);
        txtMevcut.MaxLength = 64;
        txtMevcut.Name = "txtMevcut";
        txtMevcut.PlaceholderText = "Mevcut parolanız";
        txtMevcut.Size = new Size(400, 28);
        txtMevcut.UseSystemPasswordChar = true;

        lblYeniEtiket.AutoSize = false;
        lblYeniEtiket.Font = new Font("Segoe UI", 8.75F);
        lblYeniEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblYeniEtiket.Margin = new Padding(0, 0, 0, 2);
        lblYeniEtiket.Name = "lblYeniEtiket";
        lblYeniEtiket.Size = new Size(400, 18);
        lblYeniEtiket.Text = "Yeni Parola";

        txtYeni.BorderStyle = BorderStyle.FixedSingle;
        txtYeni.Margin = new Padding(0, 0, 0, 8);
        txtYeni.MaxLength = 64;
        txtYeni.Name = "txtYeni";
        txtYeni.PlaceholderText = "En az 4 karakter";
        txtYeni.Size = new Size(400, 28);
        txtYeni.UseSystemPasswordChar = true;

        lblYeniTekrarEtiket.AutoSize = false;
        lblYeniTekrarEtiket.Font = new Font("Segoe UI", 8.75F);
        lblYeniTekrarEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblYeniTekrarEtiket.Margin = new Padding(0, 0, 0, 2);
        lblYeniTekrarEtiket.Name = "lblYeniTekrarEtiket";
        lblYeniTekrarEtiket.Size = new Size(400, 18);
        lblYeniTekrarEtiket.Text = "Yeni Parola (Tekrar)";

        txtYeniTekrar.BorderStyle = BorderStyle.FixedSingle;
        txtYeniTekrar.Margin = new Padding(0, 0, 0, 8);
        txtYeniTekrar.MaxLength = 64;
        txtYeniTekrar.Name = "txtYeniTekrar";
        txtYeniTekrar.PlaceholderText = "Yeni parolayı tekrar girin";
        txtYeniTekrar.Size = new Size(400, 28);
        txtYeniTekrar.UseSystemPasswordChar = true;

        lblHata.AutoSize = false;
        lblHata.Font = new Font("Segoe UI", 8.75F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Margin = new Padding(0, 2, 0, 6);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(400, 36);

        pnlAlt.BackColor = Color.FromArgb(249, 250, 251);
        pnlAlt.Controls.Add(pnlButonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(448, 58);

        pnlButonlar.Dock = DockStyle.Fill;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Controls.Add(btnKaydet);
        pnlButonlar.Controls.Add(btnIptal);
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(24, 8, 24, 8);

        btnKaydet.Margin = new Padding(10, 0, 0, 0);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(140, 42);
        btnKaydet.Text = "Parolayı Güncelle";

        btnIptal.Margin = new Padding(10, 0, 0, 0);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 42);
        btnIptal.Stil = ButonStili.Ikincil;
        btnIptal.Text = "Vazgeç";

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(448, 420);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ParolaDegistirFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Parola Değiştir";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
