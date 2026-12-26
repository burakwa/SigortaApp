#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class TarifeFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblUrun;
    private ComboBox cmbUrun;
    private Label lblGrup;
    private ComboBox cmbGrup;
    private Label lblYasMin;
    private NumericUpDown numYasMin;
    private Label lblYasMax;
    private NumericUpDown numYasMax;
    private Label lblYillikPrim;
    private NumericUpDown numYillikPrim;
    private Label lblBaslangic;
    private DateTimePicker dtBaslangic;
    private Label lblBitis;
    private DateTimePicker dtBitis;
    private CheckBox chkSuresiz;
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
        lblUrun = new Label();
        cmbUrun = new ComboBox();
        lblGrup = new Label();
        cmbGrup = new ComboBox();
        lblYasMin = new Label();
        numYasMin = new NumericUpDown();
        lblYasMax = new Label();
        numYasMax = new NumericUpDown();
        lblYillikPrim = new Label();
        numYillikPrim = new NumericUpDown();
        lblBaslangic = new Label();
        dtBaslangic = new DateTimePicker();
        lblBitis = new Label();
        dtBitis = new DateTimePicker();
        chkSuresiz = new CheckBox();
        lblHata = new Label();
        pnlAlt = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnIptal = new YuvarlakButon();
        btnKaydet = new YuvarlakButon();
        pnlAlanlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numYasMin).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numYasMax).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numYillikPrim).BeginInit();
        pnlAlt.SuspendLayout();
        pnlButonlar.SuspendLayout();
        SuspendLayout();

        pnlAlanlar.AutoScroll = true;
        pnlAlanlar.Controls.Add(lblBaslik);
        pnlAlanlar.Controls.Add(lblAlt);
        pnlAlanlar.Controls.Add(lblUrun);
        pnlAlanlar.Controls.Add(cmbUrun);
        pnlAlanlar.Controls.Add(lblGrup);
        pnlAlanlar.Controls.Add(cmbGrup);
        pnlAlanlar.Controls.Add(lblYasMin);
        pnlAlanlar.Controls.Add(numYasMin);
        pnlAlanlar.Controls.Add(lblYasMax);
        pnlAlanlar.Controls.Add(numYasMax);
        pnlAlanlar.Controls.Add(lblYillikPrim);
        pnlAlanlar.Controls.Add(numYillikPrim);
        pnlAlanlar.Controls.Add(lblBaslangic);
        pnlAlanlar.Controls.Add(dtBaslangic);
        pnlAlanlar.Controls.Add(lblBitis);
        pnlAlanlar.Controls.Add(dtBitis);
        pnlAlanlar.Controls.Add(chkSuresiz);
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
        lblBaslik.Text = "Tarife Satırı Ekle";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        lblAlt.AutoSize = false;
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Margin = new Padding(0, 0, 0, 10);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(552, 22);
        lblAlt.Text = "Ürün, grup ve yaş aralığına göre yıllık net prim tanımlar.";
        lblAlt.TextAlign = ContentAlignment.MiddleLeft;

        lblUrun.AutoSize = true;
        lblUrun.Font = new Font("Segoe UI Semibold", 9.5F);
        lblUrun.ForeColor = Color.FromArgb(51, 65, 85);
        lblUrun.Margin = new Padding(0, 0, 0, 4);
        lblUrun.Name = "lblUrun";
        lblUrun.Text = "Ürün";

        cmbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbUrun.Font = new Font("Segoe UI", 10F);
        cmbUrun.FormattingEnabled = true;
        cmbUrun.Margin = new Padding(0, 0, 0, 8);
        cmbUrun.Name = "cmbUrun";
        cmbUrun.Size = new Size(552, 30);

        lblGrup.AutoSize = true;
        lblGrup.Font = new Font("Segoe UI Semibold", 9.5F);
        lblGrup.ForeColor = Color.FromArgb(51, 65, 85);
        lblGrup.Margin = new Padding(0, 0, 0, 4);
        lblGrup.Name = "lblGrup";
        lblGrup.Text = "Tarife Grubu";

        cmbGrup.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGrup.Font = new Font("Segoe UI", 10F);
        cmbGrup.FormattingEnabled = true;
        cmbGrup.Items.AddRange(new object[] { "Bireysel", "Aile", "Kurumsal" });
        cmbGrup.Margin = new Padding(0, 0, 0, 8);
        cmbGrup.Name = "cmbGrup";
        cmbGrup.Size = new Size(260, 30);

        lblYasMin.AutoSize = true;
        lblYasMin.Font = new Font("Segoe UI Semibold", 9.5F);
        lblYasMin.ForeColor = Color.FromArgb(51, 65, 85);
        lblYasMin.Margin = new Padding(0, 0, 0, 4);
        lblYasMin.Name = "lblYasMin";
        lblYasMin.Text = "Minimum Yaş";

        numYasMin.Font = new Font("Segoe UI", 10F);
        numYasMin.Margin = new Padding(0, 0, 0, 8);
        numYasMin.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
        numYasMin.Name = "numYasMin";
        numYasMin.Size = new Size(160, 28);

        lblYasMax.AutoSize = true;
        lblYasMax.Font = new Font("Segoe UI Semibold", 9.5F);
        lblYasMax.ForeColor = Color.FromArgb(51, 65, 85);
        lblYasMax.Margin = new Padding(0, 0, 0, 4);
        lblYasMax.Name = "lblYasMax";
        lblYasMax.Text = "Maksimum Yaş";

        numYasMax.Font = new Font("Segoe UI", 10F);
        numYasMax.Margin = new Padding(0, 0, 0, 8);
        numYasMax.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
        numYasMax.Name = "numYasMax";
        numYasMax.Size = new Size(160, 28);
        numYasMax.Value = new decimal(new int[] { 120, 0, 0, 0 });

        lblYillikPrim.AutoSize = true;
        lblYillikPrim.Font = new Font("Segoe UI Semibold", 9.5F);
        lblYillikPrim.ForeColor = Color.FromArgb(51, 65, 85);
        lblYillikPrim.Margin = new Padding(0, 0, 0, 4);
        lblYillikPrim.Name = "lblYillikPrim";
        lblYillikPrim.Text = "Yıllık Net Prim (₺)";

        numYillikPrim.DecimalPlaces = 2;
        numYillikPrim.Font = new Font("Segoe UI", 10F);
        numYillikPrim.Increment = new decimal(new int[] { 500, 0, 0, 0 });
        numYillikPrim.Margin = new Padding(0, 0, 0, 8);
        numYillikPrim.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numYillikPrim.Name = "numYillikPrim";
        numYillikPrim.Size = new Size(220, 28);
        numYillikPrim.ThousandsSeparator = true;

        lblBaslangic.AutoSize = true;
        lblBaslangic.Font = new Font("Segoe UI Semibold", 9.5F);
        lblBaslangic.ForeColor = Color.FromArgb(51, 65, 85);
        lblBaslangic.Margin = new Padding(0, 0, 0, 4);
        lblBaslangic.Name = "lblBaslangic";
        lblBaslangic.Text = "Geçerlilik Başlangıcı";

        dtBaslangic.Font = new Font("Segoe UI", 10F);
        dtBaslangic.Format = DateTimePickerFormat.Short;
        dtBaslangic.Margin = new Padding(0, 0, 0, 8);
        dtBaslangic.Name = "dtBaslangic";
        dtBaslangic.Size = new Size(260, 28);

        lblBitis.AutoSize = true;
        lblBitis.Font = new Font("Segoe UI Semibold", 9.5F);
        lblBitis.ForeColor = Color.FromArgb(51, 65, 85);
        lblBitis.Margin = new Padding(0, 0, 0, 4);
        lblBitis.Name = "lblBitis";
        lblBitis.Text = "Geçerlilik Bitişi";

        dtBitis.Font = new Font("Segoe UI", 10F);
        dtBitis.Format = DateTimePickerFormat.Short;
        dtBitis.Margin = new Padding(0, 0, 0, 4);
        dtBitis.Name = "dtBitis";
        dtBitis.Size = new Size(260, 28);

        chkSuresiz.AutoSize = true;
        chkSuresiz.Font = new Font("Segoe UI", 9.5F);
        chkSuresiz.ForeColor = Color.FromArgb(51, 65, 85);
        chkSuresiz.Margin = new Padding(0, 0, 0, 6);
        chkSuresiz.Name = "chkSuresiz";
        chkSuresiz.Text = "Süresiz (bitiş tarihi yok)";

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
        ClientSize = new Size(600, 720);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        KeyPreview = true;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(560, 620);
        Name = "TarifeFormu";
        Padding = new Padding(24);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Tarife Satırı";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numYasMin).EndInit();
        ((System.ComponentModel.ISupportInitialize)numYasMax).EndInit();
        ((System.ComponentModel.ISupportInitialize)numYillikPrim).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
