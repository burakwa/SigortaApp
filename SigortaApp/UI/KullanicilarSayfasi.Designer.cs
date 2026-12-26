#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class KullanicilarSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private Panel pnlArac;
    private AramaKutusu araKullanici;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnYeni;
    private YuvarlakButon btnDuzenle;
    private YuvarlakButon btnSil;
    private KartPanel kartKullanicilar;
    private DataGridView gridKullanicilar;
    private Label lblSayi;
    private DataGridViewTextBoxColumn colKullaniciAdi;
    private DataGridViewTextBoxColumn colAdSoyad;
    private DataGridViewTextBoxColumn colRol;
    private DataGridViewTextBoxColumn colDurum;
    private DataGridViewTextBoxColumn colSonGiris;
    private DataGridViewTextBoxColumn colOlusturma;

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
        pnlArac = new Panel();
        araKullanici = new AramaKutusu();
        pnlButonlar = new FlowLayoutPanel();
        btnYeni = new YuvarlakButon();
        btnDuzenle = new YuvarlakButon();
        btnSil = new YuvarlakButon();
        kartKullanicilar = new KartPanel();
        gridKullanicilar = new DataGridView();
        lblSayi = new Label();
        colKullaniciAdi = new DataGridViewTextBoxColumn();
        colAdSoyad = new DataGridViewTextBoxColumn();
        colRol = new DataGridViewTextBoxColumn();
        colDurum = new DataGridViewTextBoxColumn();
        colSonGiris = new DataGridViewTextBoxColumn();
        colOlusturma = new DataGridViewTextBoxColumn();
        pnlBaslik.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartKullanicilar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridKullanicilar).BeginInit();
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
        lblAlt.Text = "Sistem kullanıcılarını yönetin, rollerini ve parolalarını güncelleyin";

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Kullanıcılar";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        pnlArac.Dock = DockStyle.Top;
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(1100, 54);
        pnlArac.Controls.Add(pnlButonlar);
        pnlArac.Controls.Add(araKullanici);

        araKullanici.BackColor = Color.White;
        araKullanici.Ipucu = "Kullanıcı adı veya ad soyad ara...";
        araKullanici.Location = new Point(0, 4);
        araKullanici.Name = "araKullanici";
        araKullanici.Size = new Size(300, 38);
        araKullanici.TabIndex = 0;

        pnlButonlar.AutoSize = true;
        pnlButonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 4, 0, 0);
        pnlButonlar.Size = new Size(320, 54);
        pnlButonlar.TabIndex = 1;
        pnlButonlar.WrapContents = false;
        pnlButonlar.Controls.Add(btnYeni);
        pnlButonlar.Controls.Add(btnDuzenle);
        pnlButonlar.Controls.Add(btnSil);

        btnYeni.Margin = new Padding(8, 0, 0, 0);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(134, 38);
        btnYeni.TabIndex = 0;
        btnYeni.Text = "+  Yeni Kullanıcı";

        btnDuzenle.Margin = new Padding(8, 0, 0, 0);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(88, 38);
        btnDuzenle.Stil = ButonStili.Ikincil;
        btnDuzenle.TabIndex = 1;
        btnDuzenle.Text = "Düzenle";

        btnSil.Margin = new Padding(8, 0, 0, 0);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(72, 38);
        btnSil.Stil = ButonStili.Tehlike;
        btnSil.TabIndex = 2;
        btnSil.Text = "Sil";

        kartKullanicilar.BackColor = Color.White;
        kartKullanicilar.Dock = DockStyle.Fill;
        kartKullanicilar.Margin = new Padding(0);
        kartKullanicilar.Name = "kartKullanicilar";
        kartKullanicilar.Controls.Add(gridKullanicilar);

        gridKullanicilar.AutoGenerateColumns = false;
        gridKullanicilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridKullanicilar.Columns.AddRange(new DataGridViewColumn[] { colKullaniciAdi, colAdSoyad, colRol, colDurum, colSonGiris, colOlusturma });
        gridKullanicilar.Dock = DockStyle.Fill;
        gridKullanicilar.Name = "gridKullanicilar";

        colKullaniciAdi.DataPropertyName = "KullaniciAdi";
        colKullaniciAdi.FillWeight = 15F;
        colKullaniciAdi.HeaderText = "KULLANICI ADI";
        colKullaniciAdi.Name = "colKullaniciAdi";

        colAdSoyad.DataPropertyName = "AdSoyad";
        colAdSoyad.FillWeight = 24F;
        colAdSoyad.HeaderText = "AD SOYAD";
        colAdSoyad.Name = "colAdSoyad";

        colRol.DataPropertyName = "RolMetni";
        colRol.FillWeight = 12F;
        colRol.HeaderText = "ROL";
        colRol.Name = "colRol";

        colDurum.DataPropertyName = "DurumMetni";
        colDurum.FillWeight = 12F;
        colDurum.HeaderText = "DURUM";
        colDurum.Name = "colDurum";

        colSonGiris.DataPropertyName = "SonGirisMetni";
        colSonGiris.FillWeight = 21F;
        colSonGiris.HeaderText = "SON GİRİŞ";
        colSonGiris.Name = "colSonGiris";

        colOlusturma.DataPropertyName = "OlusturmaTarihi";
        colOlusturma.FillWeight = 16F;
        colOlusturma.HeaderText = "OLUŞTURMA";
        colOlusturma.Name = "colOlusturma";

        lblSayi.AutoSize = false;
        lblSayi.Dock = DockStyle.Bottom;
        lblSayi.Font = new Font("Segoe UI", 8.5F);
        lblSayi.ForeColor = Color.FromArgb(100, 116, 139);
        lblSayi.Name = "lblSayi";
        lblSayi.Size = new Size(1100, 28);
        lblSayi.TextAlign = ContentAlignment.BottomLeft;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(kartKullanicilar);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Controls.Add(pnlBaslik);
        Name = "KullanicilarSayfasi";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        kartKullanicilar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridKullanicilar).EndInit();
        ResumeLayout(false);
    }
}
