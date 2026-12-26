#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.UI;

partial class TanimlarSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private FlowLayoutPanel pnlSekmeler;
    private YuvarlakButon btnTarifeler;
    private YuvarlakButon btnVergiler;
    private YuvarlakButon btnKisaDonem;
    private Panel pnlArac;
    private Label lblSekmeAciklama;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnYeni;
    private YuvarlakButon btnDuzenle;
    private YuvarlakButon btnSil;
    private KartPanel kartTanimlar;
    private DataGridView gridTanimlar;
    private Label lblSayi;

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
        pnlSekmeler = new FlowLayoutPanel();
        btnTarifeler = new YuvarlakButon();
        btnVergiler = new YuvarlakButon();
        btnKisaDonem = new YuvarlakButon();
        pnlArac = new Panel();
        lblSekmeAciklama = new Label();
        pnlButonlar = new FlowLayoutPanel();
        btnYeni = new YuvarlakButon();
        btnDuzenle = new YuvarlakButon();
        btnSil = new YuvarlakButon();
        kartTanimlar = new KartPanel();
        gridTanimlar = new DataGridView();
        lblSayi = new Label();
        pnlBaslik.SuspendLayout();
        pnlSekmeler.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartTanimlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridTanimlar).BeginInit();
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
        lblAlt.Text = "Tarife, vergi ve kısa dönem iptal oranı tanımlarını yönetin";

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 17.5F);
        lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(1100, 38);
        lblBaslik.Text = "Tanımlar";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        pnlSekmeler.Dock = DockStyle.Top;
        pnlSekmeler.FlowDirection = FlowDirection.LeftToRight;
        pnlSekmeler.Name = "pnlSekmeler";
        pnlSekmeler.Padding = new Padding(0, 2, 0, 0);
        pnlSekmeler.Size = new Size(1100, 46);
        pnlSekmeler.WrapContents = false;
        pnlSekmeler.Controls.Add(btnTarifeler);
        pnlSekmeler.Controls.Add(btnVergiler);
        pnlSekmeler.Controls.Add(btnKisaDonem);

        btnTarifeler.Margin = new Padding(0, 0, 8, 0);
        btnTarifeler.Name = "btnTarifeler";
        btnTarifeler.Size = new Size(124, 36);
        btnTarifeler.Text = "Tarifeler";

        btnVergiler.Margin = new Padding(0, 0, 8, 0);
        btnVergiler.Name = "btnVergiler";
        btnVergiler.Size = new Size(114, 36);
        btnVergiler.Stil = ButonStili.Ikincil;
        btnVergiler.Text = "Vergiler";

        btnKisaDonem.Margin = new Padding(0, 0, 8, 0);
        btnKisaDonem.Name = "btnKisaDonem";
        btnKisaDonem.Size = new Size(128, 36);
        btnKisaDonem.Stil = ButonStili.Ikincil;
        btnKisaDonem.Text = "Kısa Dönem";

        pnlArac.Dock = DockStyle.Top;
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(1100, 52);
        pnlArac.Controls.Add(lblSekmeAciklama);
        pnlArac.Controls.Add(pnlButonlar);

        lblSekmeAciklama.AutoSize = false;
        lblSekmeAciklama.Dock = DockStyle.Fill;
        lblSekmeAciklama.Font = new Font("Segoe UI", 8.75F);
        lblSekmeAciklama.ForeColor = Color.FromArgb(100, 116, 139);
        lblSekmeAciklama.Name = "lblSekmeAciklama";
        lblSekmeAciklama.Padding = new Padding(0, 0, 12, 0);
        lblSekmeAciklama.TextAlign = ContentAlignment.MiddleLeft;

        pnlButonlar.AutoSize = true;
        pnlButonlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 4, 0, 0);
        pnlButonlar.Size = new Size(300, 52);
        pnlButonlar.WrapContents = false;
        pnlButonlar.Controls.Add(btnYeni);
        pnlButonlar.Controls.Add(btnDuzenle);
        pnlButonlar.Controls.Add(btnSil);

        btnYeni.Margin = new Padding(8, 0, 0, 0);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(110, 38);
        btnYeni.Text = "+  Yeni";

        btnDuzenle.Margin = new Padding(8, 0, 0, 0);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(88, 38);
        btnDuzenle.Stil = ButonStili.Ikincil;
        btnDuzenle.Text = "Düzenle";

        btnSil.Margin = new Padding(8, 0, 0, 0);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(72, 38);
        btnSil.Stil = ButonStili.Tehlike;
        btnSil.Text = "Sil";

        kartTanimlar.BackColor = Color.White;
        kartTanimlar.Dock = DockStyle.Fill;
        kartTanimlar.Name = "kartTanimlar";
        kartTanimlar.Controls.Add(gridTanimlar);

        gridTanimlar.AutoGenerateColumns = false;
        gridTanimlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridTanimlar.Dock = DockStyle.Fill;
        gridTanimlar.Name = "gridTanimlar";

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
        Controls.Add(kartTanimlar);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Controls.Add(pnlSekmeler);
        Controls.Add(pnlBaslik);
        Name = "TanimlarSayfasi";
        Size = new Size(1100, 760);
        pnlBaslik.ResumeLayout(false);
        pnlSekmeler.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        kartTanimlar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridTanimlar).EndInit();
        ResumeLayout(false);
    }
}
