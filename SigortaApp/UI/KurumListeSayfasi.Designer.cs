#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class KurumListeSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private Panel pnlArac;
    private AramaKutusu araKurum;
    private ComboBox cmbTur;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnYeni;
    private YuvarlakButon btnDuzenle;
    private YuvarlakButon btnSil;
    private KartPanel kartKurumlar;
    private DataGridView gridKurumlar;
    private Label lblSayi;
    private DataGridViewTextBoxColumn colKurum;
    private DataGridViewTextBoxColumn colTur;
    private DataGridViewTextBoxColumn colSehir;
    private DataGridViewTextBoxColumn colTelefon;
    private DataGridViewTextBoxColumn colIndirim;
    private DataGridViewTextBoxColumn colBitis;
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
        araKurum = new AramaKutusu();
        cmbTur = new ComboBox();
        pnlButonlar = new FlowLayoutPanel();
        btnYeni = new YuvarlakButon();
        btnDuzenle = new YuvarlakButon();
        btnSil = new YuvarlakButon();
        kartKurumlar = new KartPanel();
        gridKurumlar = new DataGridView();
        lblSayi = new Label();
        colKurum = new DataGridViewTextBoxColumn();
        colTur = new DataGridViewTextBoxColumn();
        colSehir = new DataGridViewTextBoxColumn();
        colTelefon = new DataGridViewTextBoxColumn();
        colIndirim = new DataGridViewTextBoxColumn();
        colBitis = new DataGridViewTextBoxColumn();
        colDurum = new DataGridViewTextBoxColumn();
        pnlBaslik.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartKurumlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridKurumlar).BeginInit();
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
        lblAlt.Text = "Anlaşmalı hastane, tıp merkezi ve sağlık kuruluşlarını yönetin";

        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Anlaşmalı Kurumlar";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        pnlArac.Controls.Add(pnlButonlar);
        pnlArac.Controls.Add(cmbTur);
        pnlArac.Controls.Add(araKurum);
        pnlArac.Dock = DockStyle.Top;
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(1100, 54);

        araKurum.BackColor = Color.White;
        araKurum.Ipucu = "Kurum adı, şehir veya telefon ara...";
        araKurum.Location = new Point(0, 4);
        araKurum.Name = "araKurum";
        araKurum.Size = new Size(265, 38);
        araKurum.TabIndex = 0;

        cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTur.Font = new Font("Segoe UI", 9.5F);
        cmbTur.Items.AddRange(new object[] { "Tümü", "Hastane", "Tıp Merkezi", "Poliklinik", "Laboratuvar", "Görüntüleme Merkezi", "Eczane", "Diğer" });
        cmbTur.Location = new Point(275, 10);
        cmbTur.Name = "cmbTur";
        cmbTur.Size = new Size(170, 25);
        cmbTur.TabIndex = 1;

        pnlButonlar.AutoSize = true;
        pnlButonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlButonlar.Controls.Add(btnYeni);
        pnlButonlar.Controls.Add(btnDuzenle);
        pnlButonlar.Controls.Add(btnSil);
        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 4, 0, 0);
        pnlButonlar.Size = new Size(305, 54);
        pnlButonlar.TabIndex = 2;
        pnlButonlar.WrapContents = false;

        btnYeni.Margin = new Padding(8, 0, 0, 0);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(124, 38);
        btnYeni.TabIndex = 0;
        btnYeni.Text = "+  Yeni Kurum";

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

        kartKurumlar.BackColor = Color.White;
        kartKurumlar.Controls.Add(gridKurumlar);
        kartKurumlar.Dock = DockStyle.Fill;
        kartKurumlar.Name = "kartKurumlar";
        kartKurumlar.Size = new Size(1100, 610);

        gridKurumlar.AutoGenerateColumns = false;
        gridKurumlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridKurumlar.Columns.AddRange(new DataGridViewColumn[] { colKurum, colTur, colSehir, colTelefon, colIndirim, colBitis, colDurum });
        gridKurumlar.Dock = DockStyle.Fill;
        gridKurumlar.Name = "gridKurumlar";

        colKurum.DataPropertyName = "Ad";
        colKurum.FillWeight = 24F;
        colKurum.HeaderText = "KURUM";
        colKurum.MinimumWidth = 140;
        colKurum.Name = "colKurum";

        colTur.DataPropertyName = "TurMetni";
        colTur.FillWeight = 16F;
        colTur.HeaderText = "TÜR";
        colTur.MinimumWidth = 110;
        colTur.Name = "colTur";

        colSehir.DataPropertyName = "Sehir";
        colSehir.FillWeight = 12F;
        colSehir.HeaderText = "ŞEHİR";
        colSehir.MinimumWidth = 85;
        colSehir.Name = "colSehir";

        colTelefon.DataPropertyName = "Telefon";
        colTelefon.FillWeight = 14F;
        colTelefon.HeaderText = "TELEFON";
        colTelefon.MinimumWidth = 105;
        colTelefon.Name = "colTelefon";

        colIndirim.DataPropertyName = "IndirimMetni";
        colIndirim.FillWeight = 9F;
        colIndirim.HeaderText = "İNDİRİM";
        colIndirim.MinimumWidth = 70;
        colIndirim.Name = "colIndirim";

        colBitis.DataPropertyName = "SozlesmeBitis";
        colBitis.FillWeight = 12F;
        colBitis.HeaderText = "SÖZ. BİTİŞ";
        colBitis.MinimumWidth = 90;
        colBitis.Name = "colBitis";

        colDurum.DataPropertyName = "Durum";
        colDurum.FillWeight = 13F;
        colDurum.HeaderText = "DURUM";
        colDurum.MinimumWidth = 88;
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
        Controls.Add(kartKurumlar);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Controls.Add(pnlBaslik);
        Name = "KurumListeSayfasi";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        kartKurumlar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridKurumlar).EndInit();
        ResumeLayout(false);
    }
}
