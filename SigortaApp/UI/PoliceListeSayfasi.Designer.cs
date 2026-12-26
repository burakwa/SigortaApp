#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class PoliceListeSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private Panel pnlArac;
    private AramaKutusu araPolice;
    private ComboBox cmbDurum;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnYeni;
    private YuvarlakButon btnDetay;
    private YuvarlakButon btnDuzenle;
    private YuvarlakButon btnIptalEt;
    private KartPanel kartPoliceler;
    private DataGridView gridPoliceler;
    private Label lblSayi;
    private DataGridViewTextBoxColumn colPoliceNo;
    private DataGridViewTextBoxColumn colMusteri;
    private DataGridViewTextBoxColumn colUrun;
    private DataGridViewTextBoxColumn colBaslangic;
    private DataGridViewTextBoxColumn colBitis;
    private DataGridViewTextBoxColumn colPrim;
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
        araPolice = new AramaKutusu();
        cmbDurum = new ComboBox();
        pnlButonlar = new FlowLayoutPanel();
        btnYeni = new YuvarlakButon();
        btnDetay = new YuvarlakButon();
        btnDuzenle = new YuvarlakButon();
        btnIptalEt = new YuvarlakButon();
        kartPoliceler = new KartPanel();
        gridPoliceler = new DataGridView();
        lblSayi = new Label();
        colPoliceNo = new DataGridViewTextBoxColumn();
        colMusteri = new DataGridViewTextBoxColumn();
        colUrun = new DataGridViewTextBoxColumn();
        colBaslangic = new DataGridViewTextBoxColumn();
        colBitis = new DataGridViewTextBoxColumn();
        colPrim = new DataGridViewTextBoxColumn();
        colDurum = new DataGridViewTextBoxColumn();
        pnlBaslik.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartPoliceler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridPoliceler).BeginInit();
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
        lblAlt.Text = "Poliçeleri görüntüleyin, detayları inceleyin veya iptal edin";

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Poliçeler";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        pnlArac.Dock = DockStyle.Top;
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(1100, 54);
        pnlArac.Controls.Add(pnlButonlar);
        pnlArac.Controls.Add(cmbDurum);
        pnlArac.Controls.Add(araPolice);

        araPolice.BackColor = Color.White;
        araPolice.Ipucu = "Poliçe no, müşteri adı veya TC ara...";
        araPolice.Location = new Point(0, 4);
        araPolice.Name = "araPolice";
        araPolice.Size = new Size(255, 38);
        araPolice.TabIndex = 0;

        cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDurum.Font = new Font("Segoe UI", 9.5F);
        cmbDurum.Items.AddRange(new object[] { "Tümü", "Aktif", "Teklif", "Süresi Dolmuş", "İptal", "Yenilendi" });
        cmbDurum.Location = new Point(265, 10);
        cmbDurum.Name = "cmbDurum";
        cmbDurum.Size = new Size(140, 25);
        cmbDurum.TabIndex = 1;

        pnlButonlar.AutoSize = true;
        pnlButonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 4, 0, 0);
        pnlButonlar.Size = new Size(410, 54);
        pnlButonlar.TabIndex = 2;
        pnlButonlar.WrapContents = false;
        pnlButonlar.Controls.Add(btnYeni);
        pnlButonlar.Controls.Add(btnDetay);
        pnlButonlar.Controls.Add(btnDuzenle);
        pnlButonlar.Controls.Add(btnIptalEt);

        btnYeni.Margin = new Padding(8, 0, 0, 0);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(124, 38);
        btnYeni.TabIndex = 0;
        btnYeni.Text = "+  Yeni Poliçe";

        btnDetay.Margin = new Padding(8, 0, 0, 0);
        btnDetay.Name = "btnDetay";
        btnDetay.Size = new Size(80, 38);
        btnDetay.Stil = ButonStili.Ikincil;
        btnDetay.TabIndex = 1;
        btnDetay.Text = "Detay";

        btnDuzenle.Margin = new Padding(8, 0, 0, 0);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(86, 38);
        btnDuzenle.Stil = ButonStili.Ikincil;
        btnDuzenle.TabIndex = 2;
        btnDuzenle.Text = "Düzenle";

        btnIptalEt.Margin = new Padding(8, 0, 0, 0);
        btnIptalEt.Name = "btnIptalEt";
        btnIptalEt.Size = new Size(84, 38);
        btnIptalEt.Stil = ButonStili.Tehlike;
        btnIptalEt.TabIndex = 3;
        btnIptalEt.Text = "İptal Et";

        kartPoliceler.BackColor = Color.White;
        kartPoliceler.Dock = DockStyle.Fill;
        kartPoliceler.Name = "kartPoliceler";
        kartPoliceler.Controls.Add(gridPoliceler);

        gridPoliceler.AutoGenerateColumns = false;
        gridPoliceler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridPoliceler.Columns.AddRange(new DataGridViewColumn[] { colPoliceNo, colMusteri, colUrun, colBaslangic, colBitis, colPrim, colDurum });
        gridPoliceler.Dock = DockStyle.Fill;
        gridPoliceler.Name = "gridPoliceler";

        colPoliceNo.DataPropertyName = "PoliceNo";
        colPoliceNo.FillWeight = 14F;
        colPoliceNo.HeaderText = "POLİÇE NO";
        colPoliceNo.Name = "colPoliceNo";

        colMusteri.DataPropertyName = "MusteriAdSoyad";
        colMusteri.FillWeight = 20F;
        colMusteri.HeaderText = "MÜŞTERİ";
        colMusteri.Name = "colMusteri";

        colUrun.DataPropertyName = "UrunAdi";
        colUrun.FillWeight = 20F;
        colUrun.HeaderText = "ÜRÜN";
        colUrun.Name = "colUrun";

        colBaslangic.DataPropertyName = "BaslangicTarihi";
        colBaslangic.FillWeight = 11F;
        colBaslangic.HeaderText = "BAŞLANGIÇ";
        colBaslangic.Name = "colBaslangic";

        colBitis.DataPropertyName = "BitisTarihi";
        colBitis.FillWeight = 11F;
        colBitis.HeaderText = "BİTİŞ";
        colBitis.Name = "colBitis";

        colPrim.DataPropertyName = "Prim";
        colPrim.FillWeight = 12F;
        colPrim.HeaderText = "PRİM (₺)";
        colPrim.Name = "colPrim";

        colDurum.DataPropertyName = "Durum";
        colDurum.FillWeight = 12F;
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
        Controls.Add(kartPoliceler);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Controls.Add(pnlBaslik);
        Name = "PoliceListeSayfasi";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        kartPoliceler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridPoliceler).EndInit();
        ResumeLayout(false);
    }
}
