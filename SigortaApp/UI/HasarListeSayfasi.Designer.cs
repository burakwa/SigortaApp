#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class HasarListeSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private Panel pnlArac;
    private AramaKutusu araHasar;
    private ComboBox cmbDurum;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnYeni;
    private YuvarlakButon btnDuzenle;
    private KartPanel kartHasarlar;
    private DataGridView gridHasarlar;
    private Label lblSayi;
    private DataGridViewTextBoxColumn colTarih;
    private DataGridViewTextBoxColumn colPoliceNo;
    private DataGridViewTextBoxColumn colMusteri;
    private DataGridViewTextBoxColumn colTeminat;
    private DataGridViewTextBoxColumn colAciklama;
    private DataGridViewTextBoxColumn colTutar;
    private DataGridViewTextBoxColumn colDurum;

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
        araHasar = new AramaKutusu();
        cmbDurum = new ComboBox();
        pnlButonlar = new FlowLayoutPanel();
        btnYeni = new YuvarlakButon();
        btnDuzenle = new YuvarlakButon();
        kartHasarlar = new KartPanel();
        gridHasarlar = new DataGridView();
        lblSayi = new Label();
        colTarih = new DataGridViewTextBoxColumn();
        colPoliceNo = new DataGridViewTextBoxColumn();
        colMusteri = new DataGridViewTextBoxColumn();
        colTeminat = new DataGridViewTextBoxColumn();
        colAciklama = new DataGridViewTextBoxColumn();
        colTutar = new DataGridViewTextBoxColumn();
        colDurum = new DataGridViewTextBoxColumn();
        pnlBaslik.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartHasarlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridHasarlar).BeginInit();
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
        lblAlt.Text = "Hasar kayıtlarını görüntüleyin, yeni hasar girin ve durumunu güncelleyin";

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Hasarlar";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        pnlArac.Dock = DockStyle.Top;
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(1100, 54);
        pnlArac.Controls.Add(pnlButonlar);
        pnlArac.Controls.Add(cmbDurum);
        pnlArac.Controls.Add(araHasar);

        araHasar.BackColor = Color.White;
        araHasar.Ipucu = "Poliçe no, müşteri veya açıklama ara...";
        araHasar.Location = new Point(0, 4);
        araHasar.Name = "araHasar";
        araHasar.Size = new Size(280, 38);
        araHasar.TabIndex = 0;

        cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDurum.Font = new Font("Segoe UI", 9.5F);
        cmbDurum.Items.AddRange(new object[] { "Tümü", "Beklemede", "Onaylandı", "Reddedildi", "Ödendi" });
        cmbDurum.Location = new Point(290, 10);
        cmbDurum.Name = "cmbDurum";
        cmbDurum.Size = new Size(150, 25);
        cmbDurum.TabIndex = 1;

        pnlButonlar.AutoSize = true;
        pnlButonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 4, 0, 0);
        pnlButonlar.Size = new Size(230, 54);
        pnlButonlar.TabIndex = 2;
        pnlButonlar.WrapContents = false;
        pnlButonlar.Controls.Add(btnYeni);
        pnlButonlar.Controls.Add(btnDuzenle);

        btnYeni.Margin = new Padding(8, 0, 0, 0);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(124, 38);
        btnYeni.TabIndex = 0;
        btnYeni.Text = "+  Yeni Hasar";

        btnDuzenle.Margin = new Padding(8, 0, 0, 0);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(88, 38);
        btnDuzenle.Stil = ButonStili.Ikincil;
        btnDuzenle.TabIndex = 1;
        btnDuzenle.Text = "Düzenle";

        kartHasarlar.BackColor = Color.White;
        kartHasarlar.Dock = DockStyle.Fill;
        kartHasarlar.Name = "kartHasarlar";
        kartHasarlar.Controls.Add(gridHasarlar);

        gridHasarlar.AutoGenerateColumns = false;
        gridHasarlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridHasarlar.Columns.AddRange(new DataGridViewColumn[] { colTarih, colPoliceNo, colMusteri, colTeminat, colAciklama, colTutar, colDurum });
        gridHasarlar.Dock = DockStyle.Fill;
        gridHasarlar.Name = "gridHasarlar";

        colTarih.DataPropertyName = "HasarTarihi";
        colTarih.FillWeight = 12F;
        colTarih.HeaderText = "HASAR TARİHİ";
        colTarih.Name = "colTarih";

        colPoliceNo.DataPropertyName = "PoliceNo";
        colPoliceNo.FillWeight = 14F;
        colPoliceNo.HeaderText = "POLİÇE NO";
        colPoliceNo.Name = "colPoliceNo";

        colMusteri.DataPropertyName = "MusteriAdSoyad";
        colMusteri.FillWeight = 18F;
        colMusteri.HeaderText = "MÜŞTERİ";
        colMusteri.Name = "colMusteri";

        colTeminat.DataPropertyName = "TeminatAdi";
        colTeminat.FillWeight = 13F;
        colTeminat.HeaderText = "TEMİNAT";
        colTeminat.Name = "colTeminat";

        colAciklama.DataPropertyName = "Aciklama";
        colAciklama.FillWeight = 21F;
        colAciklama.HeaderText = "AÇIKLAMA";
        colAciklama.Name = "colAciklama";

        colTutar.DataPropertyName = "Tutar";
        colTutar.FillWeight = 11F;
        colTutar.HeaderText = "TUTAR (₺)";
        colTutar.Name = "colTutar";

        colDurum.DataPropertyName = "Durum";
        colDurum.FillWeight = 11F;
        colDurum.HeaderText = "DURUM";
        colDurum.Name = "colDurum";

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
        Controls.Add(kartHasarlar);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Controls.Add(pnlBaslik);
        Name = "HasarListeSayfasi";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        kartHasarlar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridHasarlar).EndInit();
        ResumeLayout(false);
    }
}
