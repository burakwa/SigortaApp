#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class ProvizyonListeSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private Panel pnlArac;
    private AramaKutusu araProvizyon;
    private ComboBox cmbDurum;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnYeni;
    private YuvarlakButon btnDuzenle;
    private YuvarlakButon btnSil;
    private KartPanel kartProvizyonlar;
    private DataGridView gridProvizyonlar;
    private Label lblSayi;
    private DataGridViewTextBoxColumn colProvizyonNo;
    private DataGridViewTextBoxColumn colPoliceNo;
    private DataGridViewTextBoxColumn colMusteri;
    private DataGridViewTextBoxColumn colTeminat;
    private DataGridViewTextBoxColumn colKurum;
    private DataGridViewTextBoxColumn colTalep;
    private DataGridViewTextBoxColumn colTahmini;
    private DataGridViewTextBoxColumn colOnaylanan;
    private DataGridViewTextBoxColumn colDurum;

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
        araProvizyon = new AramaKutusu();
        cmbDurum = new ComboBox();
        pnlButonlar = new FlowLayoutPanel();
        btnYeni = new YuvarlakButon();
        btnDuzenle = new YuvarlakButon();
        btnSil = new YuvarlakButon();
        kartProvizyonlar = new KartPanel();
        gridProvizyonlar = new DataGridView();
        lblSayi = new Label();
        colProvizyonNo = new DataGridViewTextBoxColumn();
        colPoliceNo = new DataGridViewTextBoxColumn();
        colMusteri = new DataGridViewTextBoxColumn();
        colTeminat = new DataGridViewTextBoxColumn();
        colKurum = new DataGridViewTextBoxColumn();
        colTalep = new DataGridViewTextBoxColumn();
        colTahmini = new DataGridViewTextBoxColumn();
        colOnaylanan = new DataGridViewTextBoxColumn();
        colDurum = new DataGridViewTextBoxColumn();
        pnlBaslik.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartProvizyonlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridProvizyonlar).BeginInit();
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
        lblAlt.Text = "Ön onay taleplerini oluşturun, onaylayın veya reddedin";

        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Provizyonlar";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        pnlArac.Controls.Add(pnlButonlar);
        pnlArac.Controls.Add(cmbDurum);
        pnlArac.Controls.Add(araProvizyon);
        pnlArac.Dock = DockStyle.Top;
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(1100, 54);

        araProvizyon.BackColor = Color.White;
        araProvizyon.Ipucu = "Provizyon no, poliçe, müşteri veya kurum ara...";
        araProvizyon.Location = new Point(0, 4);
        araProvizyon.Name = "araProvizyon";
        araProvizyon.Size = new Size(275, 38);
        araProvizyon.TabIndex = 0;

        cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDurum.Font = new Font("Segoe UI", 9.5F);
        cmbDurum.Items.AddRange(new object[] { "Tümü", "Beklemede", "Onaylandı", "Reddedildi" });
        cmbDurum.Location = new Point(285, 10);
        cmbDurum.Name = "cmbDurum";
        cmbDurum.Size = new Size(145, 25);
        cmbDurum.TabIndex = 1;

        pnlButonlar.AutoSize = true;
        pnlButonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlButonlar.Controls.Add(btnYeni);
        pnlButonlar.Controls.Add(btnDuzenle);
        pnlButonlar.Controls.Add(btnSil);
        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 4, 0, 0);
        pnlButonlar.Size = new Size(320, 54);
        pnlButonlar.TabIndex = 2;
        pnlButonlar.WrapContents = false;

        btnYeni.Margin = new Padding(8, 0, 0, 0);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(138, 38);
        btnYeni.TabIndex = 0;
        btnYeni.Text = "+  Yeni Provizyon";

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

        kartProvizyonlar.BackColor = Color.White;
        kartProvizyonlar.Controls.Add(gridProvizyonlar);
        kartProvizyonlar.Dock = DockStyle.Fill;
        kartProvizyonlar.Name = "kartProvizyonlar";
        kartProvizyonlar.Size = new Size(1100, 610);

        gridProvizyonlar.AutoGenerateColumns = false;
        gridProvizyonlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridProvizyonlar.Columns.AddRange(new DataGridViewColumn[] { colProvizyonNo, colPoliceNo, colMusteri, colTeminat, colKurum, colTalep, colTahmini, colOnaylanan, colDurum });
        gridProvizyonlar.Dock = DockStyle.Fill;
        gridProvizyonlar.Name = "gridProvizyonlar";

        colProvizyonNo.DataPropertyName = "ProvizyonNo";
        colProvizyonNo.FillWeight = 12F;
        colProvizyonNo.HeaderText = "PROVİZYON NO";
        colProvizyonNo.MinimumWidth = 96;
        colProvizyonNo.Name = "colProvizyonNo";

        colPoliceNo.DataPropertyName = "PoliceNo";
        colPoliceNo.FillWeight = 11F;
        colPoliceNo.HeaderText = "POLİÇE NO";
        colPoliceNo.MinimumWidth = 90;
        colPoliceNo.Name = "colPoliceNo";

        colMusteri.DataPropertyName = "MusteriAdSoyad";
        colMusteri.FillWeight = 15F;
        colMusteri.HeaderText = "MÜŞTERİ";
        colMusteri.MinimumWidth = 100;
        colMusteri.Name = "colMusteri";

        colTeminat.DataPropertyName = "TeminatAdi";
        colTeminat.FillWeight = 13F;
        colTeminat.HeaderText = "TEMİNAT";
        colTeminat.MinimumWidth = 85;
        colTeminat.Name = "colTeminat";

        colKurum.DataPropertyName = "KurumAdi";
        colKurum.FillWeight = 15F;
        colKurum.HeaderText = "KURUM";
        colKurum.MinimumWidth = 95;
        colKurum.Name = "colKurum";

        colTalep.DataPropertyName = "TalepTarihi";
        colTalep.FillWeight = 8.5F;
        colTalep.HeaderText = "TALEP";
        colTalep.MinimumWidth = 74;
        colTalep.Name = "colTalep";

        colTahmini.DataPropertyName = "TahminiTutar";
        colTahmini.FillWeight = 9F;
        colTahmini.HeaderText = "TAHMİNİ (₺)";
        colTahmini.MinimumWidth = 80;
        colTahmini.Name = "colTahmini";

        colOnaylanan.DataPropertyName = "OnaylananTutar";
        colOnaylanan.FillWeight = 8.5F;
        colOnaylanan.HeaderText = "ONAY (₺)";
        colOnaylanan.MinimumWidth = 74;
        colOnaylanan.Name = "colOnaylanan";

        colDurum.DataPropertyName = "Durum";
        colDurum.FillWeight = 8F;
        colDurum.HeaderText = "DURUM";
        colDurum.MinimumWidth = 76;
        colDurum.Name = "colDurum";

        lblSayi.Dock = DockStyle.Bottom;
        lblSayi.Font = new Font("Segoe UI", 8.5F);
        lblSayi.ForeColor = Color.FromArgb(100, 116, 139);
        lblSayi.Name = "lblSayi";
        lblSayi.Size = new Size(1100, 28);
        lblSayi.TextAlign = ContentAlignment.BottomLeft;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(kartProvizyonlar);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Controls.Add(pnlBaslik);
        Name = "ProvizyonListeSayfasi";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        kartProvizyonlar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridProvizyonlar).EndInit();
        ResumeLayout(false);
    }
}
