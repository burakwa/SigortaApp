#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class AileBireyleriPenceresi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private Panel pnlArac;
    private Label lblSayi;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnEkle;
    private YuvarlakButon btnDuzenle;
    private YuvarlakButon btnSil;
    private KartPanel kartAile;
    private DataGridView gridAile;
    private DataGridViewTextBoxColumn colYakinlik;
    private DataGridViewTextBoxColumn colAdSoyad;
    private DataGridViewTextBoxColumn colTc;
    private DataGridViewTextBoxColumn colDogum;
    private DataGridViewTextBoxColumn colYas;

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
        lblSayi = new Label();
        pnlButonlar = new FlowLayoutPanel();
        btnEkle = new YuvarlakButon();
        btnDuzenle = new YuvarlakButon();
        btnSil = new YuvarlakButon();
        kartAile = new KartPanel();
        gridAile = new DataGridView();
        colYakinlik = new DataGridViewTextBoxColumn();
        colAdSoyad = new DataGridViewTextBoxColumn();
        colTc = new DataGridViewTextBoxColumn();
        colDogum = new DataGridViewTextBoxColumn();
        colYas = new DataGridViewTextBoxColumn();
        pnlBaslik.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartAile.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridAile).BeginInit();
        SuspendLayout();

        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Name = "pnlBaslik";
        pnlBaslik.Size = new Size(804, 84);
        pnlBaslik.Controls.Add(lblAlt);
        pnlBaslik.Controls.Add(lblBaslik);

        lblAlt.AutoSize = false;
        lblAlt.Dock = DockStyle.Top;
        lblAlt.Font = new Font("Segoe UI", 9.75F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(804, 28);
        lblAlt.TextAlign = ContentAlignment.MiddleLeft;

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 20F);
        lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(804, 50);
        lblBaslik.Text = "Aile Bireyleri";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        pnlArac.Dock = DockStyle.Top;
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(804, 58);
        pnlArac.Controls.Add(lblSayi);
        pnlArac.Controls.Add(pnlButonlar);

        lblSayi.AutoSize = false;
        lblSayi.Dock = DockStyle.Fill;
        lblSayi.Font = new Font("Segoe UI", 9F);
        lblSayi.ForeColor = Color.FromArgb(100, 116, 139);
        lblSayi.Name = "lblSayi";
        lblSayi.Size = new Size(464, 58);
        lblSayi.TextAlign = ContentAlignment.MiddleLeft;

        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 6, 0, 0);
        pnlButonlar.Size = new Size(340, 58);
        pnlButonlar.Controls.Add(btnEkle);
        pnlButonlar.Controls.Add(btnDuzenle);
        pnlButonlar.Controls.Add(btnSil);

        btnEkle.Margin = new Padding(10, 0, 0, 0);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new Size(100, 42);
        btnEkle.Text = "+  Ekle";

        btnDuzenle.Margin = new Padding(10, 0, 0, 0);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(100, 42);
        btnDuzenle.Stil = ButonStili.Ikincil;
        btnDuzenle.Text = "Düzenle";

        btnSil.Margin = new Padding(10, 0, 0, 0);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(80, 42);
        btnSil.Stil = ButonStili.Tehlike;
        btnSil.Text = "Sil";

        kartAile.Dock = DockStyle.Fill;
        kartAile.Name = "kartAile";
        kartAile.Controls.Add(gridAile);

        gridAile.AutoGenerateColumns = false;
        gridAile.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridAile.Columns.AddRange(new DataGridViewColumn[] { colYakinlik, colAdSoyad, colTc, colDogum, colYas });
        gridAile.Dock = DockStyle.Fill;
        gridAile.Name = "gridAile";

        colYakinlik.DataPropertyName = "YakinlikMetni";
        colYakinlik.FillWeight = 14F;
        colYakinlik.HeaderText = "YAKINLIK";
        colYakinlik.Name = "colYakinlik";

        colAdSoyad.DataPropertyName = "AdSoyad";
        colAdSoyad.FillWeight = 28F;
        colAdSoyad.HeaderText = "AD SOYAD";
        colAdSoyad.Name = "colAdSoyad";

        colTc.DataPropertyName = "TcKimlikNo";
        colTc.FillWeight = 20F;
        colTc.HeaderText = "T.C. KİMLİK NO";
        colTc.Name = "colTc";

        colDogum.DataPropertyName = "DogumTarihi";
        colDogum.FillWeight = 16F;
        colDogum.HeaderText = "DOĞUM TARİHİ";
        colDogum.Name = "colDogum";

        colYas.DataPropertyName = "Yas";
        colYas.FillWeight = 8F;
        colYas.HeaderText = "YAŞ";
        colYas.Name = "colYas";

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(245, 246, 248);
        ClientSize = new Size(860, 560);
        Controls.Add(kartAile);
        Controls.Add(pnlArac);
        Controls.Add(pnlBaslik);
        Font = new Font("Segoe UI", 9.75F);
        KeyPreview = true;
        MinimumSize = new Size(760, 480);
        Name = "AileBireyleriPenceresi";
        Padding = new Padding(28);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Aile Bireyleri";
        pnlBaslik.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        kartAile.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridAile).EndInit();
        ResumeLayout(false);
    }
}
