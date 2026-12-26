#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class KisaDonemFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblGun;
    private NumericUpDown numGun;
    private Label lblOran;
    private NumericUpDown numOran;
    private Label lblHata;
    private Panel pnlAlt;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnIptal;
    private YuvarlakButon btnKaydet;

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
        lblGun = new Label();
        numGun = new NumericUpDown();
        lblOran = new Label();
        numOran = new NumericUpDown();
        lblHata = new Label();
        pnlAlt = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnIptal = new YuvarlakButon();
        btnKaydet = new YuvarlakButon();
        pnlAlanlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numGun).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numOran).BeginInit();
        pnlAlt.SuspendLayout();
        pnlButonlar.SuspendLayout();
        SuspendLayout();

        pnlAlanlar.AutoScroll = true;
        pnlAlanlar.Controls.Add(lblBaslik);
        pnlAlanlar.Controls.Add(lblAlt);
        pnlAlanlar.Controls.Add(lblGun);
        pnlAlanlar.Controls.Add(numGun);
        pnlAlanlar.Controls.Add(lblOran);
        pnlAlanlar.Controls.Add(numOran);
        pnlAlanlar.Controls.Add(lblHata);
        pnlAlanlar.Dock = DockStyle.Fill;
        pnlAlanlar.FlowDirection = FlowDirection.TopDown;
        pnlAlanlar.Name = "pnlAlanlar";
        pnlAlanlar.Padding = new Padding(0);
        pnlAlanlar.WrapContents = false;

        lblBaslik.AutoSize = false;
        lblBaslik.Font = new Font("Segoe UI Semibold", 16F);
        lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblBaslik.Margin = new Padding(0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(552, 38);
        lblBaslik.Text = "Kısa Dönem Oranı Ekle";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        lblAlt.AutoSize = false;
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Margin = new Padding(0, 0, 0, 12);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(552, 44);
        lblAlt.Text = "Poliçe en fazla bu kadar gün sürdüyse primin yüzde kaçının kazanılacağını belirler. İptalde kısa dönem tarifesi seçildiğinde kullanılır.";

        lblGun.AutoSize = true;
        lblGun.Font = new Font("Segoe UI Semibold", 9.5F);
        lblGun.ForeColor = Color.FromArgb(51, 65, 85);
        lblGun.Margin = new Padding(0, 0, 0, 4);
        lblGun.Name = "lblGun";
        lblGun.Text = "Maksimum Gün";

        numGun.Font = new Font("Segoe UI", 10F);
        numGun.Margin = new Padding(0, 0, 0, 10);
        numGun.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
        numGun.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numGun.Name = "numGun";
        numGun.Size = new Size(180, 28);
        numGun.ThousandsSeparator = true;
        numGun.Value = new decimal(new int[] { 30, 0, 0, 0 });

        lblOran.AutoSize = true;
        lblOran.Font = new Font("Segoe UI Semibold", 9.5F);
        lblOran.ForeColor = Color.FromArgb(51, 65, 85);
        lblOran.Margin = new Padding(0, 0, 0, 4);
        lblOran.Name = "lblOran";
        lblOran.Text = "Kazanılan Prim Oranı (%)";

        numOran.DecimalPlaces = 2;
        numOran.Font = new Font("Segoe UI", 10F);
        numOran.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numOran.Margin = new Padding(0, 0, 0, 8);
        numOran.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numOran.Name = "numOran";
        numOran.Size = new Size(180, 28);
        numOran.Value = new decimal(new int[] { 35, 0, 0, 0 });

        lblHata.AutoSize = false;
        lblHata.Font = new Font("Segoe UI", 9F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Margin = new Padding(0);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(552, 36);
        lblHata.Text = "";
        lblHata.TextAlign = ContentAlignment.MiddleLeft;

        pnlAlt.BackColor = Color.FromArgb(245, 246, 248);
        pnlAlt.Controls.Add(pnlButonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(552, 64);

        pnlButonlar.Dock = DockStyle.Fill;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Controls.Add(btnIptal);
        pnlButonlar.Controls.Add(btnKaydet);
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 12, 0, 10);

        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Margin = new Padding(10, 0, 0, 0);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 42);
        btnIptal.Stil = ButonStili.Ikincil;
        btnIptal.Text = "Vazgeç";

        btnKaydet.Margin = new Padding(0);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(140, 42);
        btnKaydet.Text = "Kaydet";

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(245, 246, 248);
        CancelButton = btnIptal;
        ClientSize = new Size(600, 500);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        KeyPreview = true;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(560, 460);
        Name = "KisaDonemFormu";
        Padding = new Padding(24);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Kısa Dönem Oranı";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numGun).EndInit();
        ((System.ComponentModel.ISupportInitialize)numOran).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
