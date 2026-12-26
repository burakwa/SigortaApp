#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class HatirlatmalarSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private Panel pnlArac;
    private AramaKutusu araHatirlatma;
    private ComboBox cmbTur;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnYenile;
    private YuvarlakButon btnPoliceAc;
    private KartPanel kartHatirlatmalar;
    private DataGridView gridHatirlatmalar;
    private Label lblSayi;
    private DataGridViewTextBoxColumn colTur;
    private DataGridViewTextBoxColumn colBaslik;
    private DataGridViewTextBoxColumn colMusteri;
    private DataGridViewTextBoxColumn colTarih;
    private DataGridViewTextBoxColumn colKalan;
    private DataGridViewTextBoxColumn colAciklama;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlBaslik = new Panel();
        lblAlt = new Label();
        lblBaslik = new Label();
        pnlArac = new Panel();
        araHatirlatma = new AramaKutusu();
        cmbTur = new ComboBox();
        pnlButonlar = new FlowLayoutPanel();
        btnYenile = new YuvarlakButon();
        btnPoliceAc = new YuvarlakButon();
        kartHatirlatmalar = new KartPanel();
        gridHatirlatmalar = new DataGridView();
        lblSayi = new Label();
        colTur = new DataGridViewTextBoxColumn();
        colBaslik = new DataGridViewTextBoxColumn();
        colMusteri = new DataGridViewTextBoxColumn();
        colTarih = new DataGridViewTextBoxColumn();
        colKalan = new DataGridViewTextBoxColumn();
        colAciklama = new DataGridViewTextBoxColumn();
        pnlBaslik.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartHatirlatmalar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridHatirlatmalar).BeginInit();
        SuspendLayout();

        pnlBaslik.Controls.Add(lblAlt);
        pnlBaslik.Controls.Add(lblBaslik);
        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Name = "pnlBaslik";
        pnlBaslik.Size = new Size(1100, 68);

        lblAlt.Dock = DockStyle.Top;
        lblAlt.Font = new Font("Segoe UI", 9.25F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(1100, 22);
        lblAlt.Text = "Yaklaşan yenileme, taksit vadesi ve provizyon bildirimlerini takip edin";

        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Hatırlatmalar";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        pnlArac.Controls.Add(pnlButonlar);
        pnlArac.Controls.Add(cmbTur);
        pnlArac.Controls.Add(araHatirlatma);
        pnlArac.Dock = DockStyle.Top;
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(1100, 54);

        araHatirlatma.BackColor = Color.White;
        araHatirlatma.Ipucu = "Başlık, müşteri veya açıklama ara...";
        araHatirlatma.Location = new Point(0, 4);
        araHatirlatma.Name = "araHatirlatma";
        araHatirlatma.Size = new Size(280, 38);
        araHatirlatma.TabIndex = 0;

        cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTur.Font = new Font("Segoe UI", 9.5F);
        cmbTur.Items.AddRange(new object[] { "Tümü", "Poliçe Yenileme", "Taksit", "Provizyon" });
        cmbTur.Location = new Point(290, 10);
        cmbTur.Name = "cmbTur";
        cmbTur.Size = new Size(160, 25);
        cmbTur.TabIndex = 1;

        pnlButonlar.AutoSize = true;
        pnlButonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlButonlar.Controls.Add(btnYenile);
        pnlButonlar.Controls.Add(btnPoliceAc);
        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 4, 0, 0);
        pnlButonlar.Size = new Size(230, 54);
        pnlButonlar.TabIndex = 2;
        pnlButonlar.WrapContents = false;

        btnYenile.Margin = new Padding(8, 0, 0, 0);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(96, 38);
        btnYenile.TabIndex = 0;
        btnYenile.Text = "Yenile";

        btnPoliceAc.Margin = new Padding(8, 0, 0, 0);
        btnPoliceAc.Name = "btnPoliceAc";
        btnPoliceAc.Size = new Size(116, 38);
        btnPoliceAc.Stil = ButonStili.Ikincil;
        btnPoliceAc.TabIndex = 1;
        btnPoliceAc.Text = "Poliçeyi Aç";

        kartHatirlatmalar.BackColor = Color.White;
        kartHatirlatmalar.Controls.Add(gridHatirlatmalar);
        kartHatirlatmalar.Dock = DockStyle.Fill;
        kartHatirlatmalar.Name = "kartHatirlatmalar";
        kartHatirlatmalar.Size = new Size(1100, 610);

        gridHatirlatmalar.AutoGenerateColumns = false;
        gridHatirlatmalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridHatirlatmalar.Columns.AddRange(new DataGridViewColumn[] { colTur, colBaslik, colMusteri, colTarih, colKalan, colAciklama });
        gridHatirlatmalar.Dock = DockStyle.Fill;
        gridHatirlatmalar.Name = "gridHatirlatmalar";

        colTur.DataPropertyName = "Tur";
        colTur.FillWeight = 13F;
        colTur.HeaderText = "TÜR";
        colTur.MinimumWidth = 96;
        colTur.Name = "colTur";

        colBaslik.DataPropertyName = "Baslik";
        colBaslik.FillWeight = 26F;
        colBaslik.HeaderText = "BAŞLIK";
        colBaslik.MinimumWidth = 140;
        colBaslik.Name = "colBaslik";

        colMusteri.DataPropertyName = "MusteriAdSoyad";
        colMusteri.FillWeight = 17F;
        colMusteri.HeaderText = "MÜŞTERİ";
        colMusteri.MinimumWidth = 100;
        colMusteri.Name = "colMusteri";

        colTarih.DataPropertyName = "Tarih";
        colTarih.FillWeight = 9F;
        colTarih.HeaderText = "TARİH";
        colTarih.MinimumWidth = 78;
        colTarih.Name = "colTarih";

        colKalan.DataPropertyName = "KalanGunMetni";
        colKalan.FillWeight = 12F;
        colKalan.HeaderText = "KALAN";
        colKalan.MinimumWidth = 92;
        colKalan.Name = "colKalan";

        colAciklama.DataPropertyName = "Aciklama";
        colAciklama.FillWeight = 23F;
        colAciklama.HeaderText = "AÇIKLAMA";
        colAciklama.MinimumWidth = 120;
        colAciklama.Name = "colAciklama";

        lblSayi.Dock = DockStyle.Bottom;
        lblSayi.Font = new Font("Segoe UI", 8.5F);
        lblSayi.ForeColor = Color.FromArgb(100, 116, 139);
        lblSayi.Name = "lblSayi";
        lblSayi.Size = new Size(1100, 28);
        lblSayi.TextAlign = ContentAlignment.BottomLeft;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(kartHatirlatmalar);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Controls.Add(pnlBaslik);
        Name = "HatirlatmalarSayfasi";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        kartHatirlatmalar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridHatirlatmalar).EndInit();
        ResumeLayout(false);
    }
}
