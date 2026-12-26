#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class MusteriListeSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private Panel pnlArac;
    private AramaKutusu araMusteri;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnYeni;
    private YuvarlakButon btnDuzenle;
    private YuvarlakButon btnGecmis;
    private YuvarlakButon btnSaglik;
    private YuvarlakButon btnSil;
    private KartPanel kartMusteriler;
    private DataGridView gridMusteriler;
    private Label lblSayi;
    private DataGridViewTextBoxColumn colTc;
    private DataGridViewTextBoxColumn colAdSoyad;
    private DataGridViewTextBoxColumn colTelefon;
    private DataGridViewTextBoxColumn colDogum;
    private DataGridViewTextBoxColumn colKayit;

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
        pnlButonlar = new FlowLayoutPanel();
        btnYeni = new YuvarlakButon();
        btnDuzenle = new YuvarlakButon();
        btnGecmis = new YuvarlakButon();
        btnSaglik = new YuvarlakButon();
        btnSil = new YuvarlakButon();
        araMusteri = new AramaKutusu();
        kartMusteriler = new KartPanel();
        gridMusteriler = new DataGridView();
        colTc = new DataGridViewTextBoxColumn();
        colAdSoyad = new DataGridViewTextBoxColumn();
        colTelefon = new DataGridViewTextBoxColumn();
        colDogum = new DataGridViewTextBoxColumn();
        colKayit = new DataGridViewTextBoxColumn();
        lblSayi = new Label();
        pnlBaslik.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartMusteriler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridMusteriler).BeginInit();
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
        lblAlt.Text = "Müşteri ve sigortalı kayıtlarını görüntüleyin, ekleyin ve düzenleyin";

        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Müşteriler";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        pnlArac.Controls.Add(pnlButonlar);
        pnlArac.Controls.Add(araMusteri);
        pnlArac.Dock = DockStyle.Top;
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(1100, 54);

        araMusteri.BackColor = Color.White;
        araMusteri.Ipucu = "TC, ad soyad veya telefon ara...";
        araMusteri.Location = new Point(0, 4);
        araMusteri.Name = "araMusteri";
        araMusteri.Size = new Size(280, 38);
        araMusteri.TabIndex = 0;

        pnlButonlar.AutoSize = true;
        pnlButonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlButonlar.Controls.Add(btnYeni);
        pnlButonlar.Controls.Add(btnDuzenle);
        pnlButonlar.Controls.Add(btnGecmis);
        pnlButonlar.Controls.Add(btnSaglik);
        pnlButonlar.Controls.Add(btnSil);
        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 4, 0, 0);
        pnlButonlar.Size = new Size(520, 54);
        pnlButonlar.TabIndex = 1;
        pnlButonlar.WrapContents = false;

        btnYeni.Margin = new Padding(8, 0, 0, 0);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(132, 38);
        btnYeni.TabIndex = 0;
        btnYeni.Text = "+  Yeni Müşteri";

        btnDuzenle.Margin = new Padding(8, 0, 0, 0);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(88, 38);
        btnDuzenle.Stil = ButonStili.Ikincil;
        btnDuzenle.TabIndex = 1;
        btnDuzenle.Text = "Düzenle";

        btnGecmis.Margin = new Padding(8, 0, 0, 0);
        btnGecmis.Name = "btnGecmis";
        btnGecmis.Size = new Size(86, 38);
        btnGecmis.Stil = ButonStili.Ikincil;
        btnGecmis.TabIndex = 2;
        btnGecmis.Text = "Geçmiş";

        btnSaglik.Margin = new Padding(8, 0, 0, 0);
        btnSaglik.Name = "btnSaglik";
        btnSaglik.Size = new Size(112, 38);
        btnSaglik.Stil = ButonStili.Ikincil;
        btnSaglik.TabIndex = 3;
        btnSaglik.Text = "Sağlık Beyanı";

        btnSil.Margin = new Padding(8, 0, 0, 0);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(72, 38);
        btnSil.Stil = ButonStili.Tehlike;
        btnSil.TabIndex = 4;
        btnSil.Text = "Sil";

        kartMusteriler.BackColor = Color.White;
        kartMusteriler.Controls.Add(gridMusteriler);
        kartMusteriler.Dock = DockStyle.Fill;
        kartMusteriler.Name = "kartMusteriler";
        kartMusteriler.Size = new Size(1100, 610);

        gridMusteriler.AutoGenerateColumns = false;
        gridMusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridMusteriler.Columns.AddRange(new DataGridViewColumn[] { colTc, colAdSoyad, colTelefon, colDogum, colKayit });
        gridMusteriler.Dock = DockStyle.Fill;
        gridMusteriler.Name = "gridMusteriler";

        colTc.DataPropertyName = "TcKimlikNo";
        colTc.FillWeight = 18F;
        colTc.HeaderText = "T.C. KİMLİK NO";
        colTc.Name = "colTc";

        colAdSoyad.DataPropertyName = "AdSoyad";
        colAdSoyad.FillWeight = 27F;
        colAdSoyad.HeaderText = "AD SOYAD";
        colAdSoyad.Name = "colAdSoyad";

        colTelefon.DataPropertyName = "Telefon";
        colTelefon.FillWeight = 17F;
        colTelefon.HeaderText = "TELEFON";
        colTelefon.Name = "colTelefon";

        colDogum.DataPropertyName = "DogumTarihi";
        colDogum.FillWeight = 15F;
        colDogum.HeaderText = "DOĞUM TARİHİ";
        colDogum.Name = "colDogum";

        colKayit.DataPropertyName = "KayitTarihi";
        colKayit.FillWeight = 23F;
        colKayit.HeaderText = "KAYIT TARİHİ";
        colKayit.Name = "colKayit";

        lblSayi.Dock = DockStyle.Bottom;
        lblSayi.Font = new Font("Segoe UI", 8.5F);
        lblSayi.ForeColor = Color.FromArgb(100, 116, 139);
        lblSayi.Name = "lblSayi";
        lblSayi.Size = new Size(1100, 28);
        lblSayi.TextAlign = ContentAlignment.BottomLeft;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(kartMusteriler);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Controls.Add(pnlBaslik);
        Name = "MusteriListeSayfasi";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        kartMusteriler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridMusteriler).EndInit();
        ResumeLayout(false);
    }
}
