#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class UrunTeminatiFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblTeminatEtiket;
    private ComboBox cmbTeminat;
    private TextBox txtTeminat;
    private Label lblLimitEtiket;
    private CheckBox chkLimitsiz;
    private NumericUpDown numLimit;
    private Label lblKatilimEtiket;
    private NumericUpDown numKatilim;
    private Label lblBeklemeEtiket;
    private NumericUpDown numBekleme;
    private Label lblIstisnaEtiket;
    private TextBox txtIstisna;
    private Label lblHata;
    private Panel pnlAlt;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnKaydet;
    private YuvarlakButon btnIptal;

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
        lblTeminatEtiket = new Label();
        cmbTeminat = new ComboBox();
        txtTeminat = new TextBox();
        lblLimitEtiket = new Label();
        chkLimitsiz = new CheckBox();
        numLimit = new NumericUpDown();
        lblKatilimEtiket = new Label();
        numKatilim = new NumericUpDown();
        lblBeklemeEtiket = new Label();
        numBekleme = new NumericUpDown();
        lblIstisnaEtiket = new Label();
        txtIstisna = new TextBox();
        lblHata = new Label();
        pnlAlt = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnKaydet = new YuvarlakButon();
        btnIptal = new YuvarlakButon();
        pnlAlanlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numLimit).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numKatilim).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numBekleme).BeginInit();
        pnlAlt.SuspendLayout();
        pnlButonlar.SuspendLayout();
        SuspendLayout();

        pnlAlanlar.AutoScroll = true;
        pnlAlanlar.BackColor = Color.White;
        pnlAlanlar.Controls.Add(lblBaslik);
        pnlAlanlar.Controls.Add(lblAlt);
        pnlAlanlar.Controls.Add(lblTeminatEtiket);
        pnlAlanlar.Controls.Add(cmbTeminat);
        pnlAlanlar.Controls.Add(txtTeminat);
        pnlAlanlar.Controls.Add(lblLimitEtiket);
        pnlAlanlar.Controls.Add(chkLimitsiz);
        pnlAlanlar.Controls.Add(numLimit);
        pnlAlanlar.Controls.Add(lblKatilimEtiket);
        pnlAlanlar.Controls.Add(numKatilim);
        pnlAlanlar.Controls.Add(lblBeklemeEtiket);
        pnlAlanlar.Controls.Add(numBekleme);
        pnlAlanlar.Controls.Add(lblIstisnaEtiket);
        pnlAlanlar.Controls.Add(txtIstisna);
        pnlAlanlar.Controls.Add(lblHata);
        pnlAlanlar.Dock = DockStyle.Fill;
        pnlAlanlar.FlowDirection = FlowDirection.TopDown;
        pnlAlanlar.Name = "pnlAlanlar";
        pnlAlanlar.Padding = new Padding(24, 18, 24, 8);
        pnlAlanlar.WrapContents = false;

        lblBaslik.AutoSize = false;
        lblBaslik.Font = new Font("Segoe UI Semibold", 18F);
        lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblBaslik.Margin = new Padding(0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(390, 38);

        lblAlt.AutoSize = false;
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Margin = new Padding(0, 0, 0, 12);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(390, 20);

        lblTeminatEtiket.AutoSize = false;
        lblTeminatEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTeminatEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTeminatEtiket.Margin = new Padding(0, 0, 0, 2);
        lblTeminatEtiket.Name = "lblTeminatEtiket";
        lblTeminatEtiket.Size = new Size(390, 18);
        lblTeminatEtiket.Text = "Teminat";

        cmbTeminat.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        cmbTeminat.AutoCompleteSource = AutoCompleteSource.ListItems;
        cmbTeminat.DisplayMember = "Ad";
        cmbTeminat.DropDownStyle = ComboBoxStyle.DropDown;
        cmbTeminat.Margin = new Padding(0, 0, 0, 8);
        cmbTeminat.Name = "cmbTeminat";
        cmbTeminat.Size = new Size(390, 28);
        cmbTeminat.ValueMember = "Id";

        txtTeminat.BorderStyle = BorderStyle.FixedSingle;
        txtTeminat.Margin = new Padding(0, 0, 0, 8);
        txtTeminat.Name = "txtTeminat";
        txtTeminat.ReadOnly = true;
        txtTeminat.Size = new Size(390, 28);

        lblLimitEtiket.AutoSize = false;
        lblLimitEtiket.Font = new Font("Segoe UI", 8.75F);
        lblLimitEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblLimitEtiket.Margin = new Padding(0, 0, 0, 2);
        lblLimitEtiket.Name = "lblLimitEtiket";
        lblLimitEtiket.Size = new Size(390, 18);
        lblLimitEtiket.Text = "Limit (₺)";

        chkLimitsiz.AutoSize = true;
        chkLimitsiz.ForeColor = Color.FromArgb(17, 24, 39);
        chkLimitsiz.Margin = new Padding(0, 0, 0, 4);
        chkLimitsiz.Name = "chkLimitsiz";
        chkLimitsiz.Text = "Limitsiz";

        numLimit.BorderStyle = BorderStyle.FixedSingle;
        numLimit.DecimalPlaces = 2;
        numLimit.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
        numLimit.Margin = new Padding(0, 0, 0, 8);
        numLimit.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numLimit.Name = "numLimit";
        numLimit.Size = new Size(390, 28);
        numLimit.ThousandsSeparator = true;

        lblKatilimEtiket.AutoSize = false;
        lblKatilimEtiket.Font = new Font("Segoe UI", 8.75F);
        lblKatilimEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblKatilimEtiket.Margin = new Padding(0, 0, 0, 2);
        lblKatilimEtiket.Name = "lblKatilimEtiket";
        lblKatilimEtiket.Size = new Size(390, 18);
        lblKatilimEtiket.Text = "Katılım Payı (%)";

        numKatilim.BorderStyle = BorderStyle.FixedSingle;
        numKatilim.DecimalPlaces = 2;
        numKatilim.Increment = new decimal(new int[] { 5, 0, 0, 0 });
        numKatilim.Margin = new Padding(0, 0, 0, 8);
        numKatilim.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numKatilim.Name = "numKatilim";
        numKatilim.Size = new Size(390, 28);

        lblBeklemeEtiket.AutoSize = false;
        lblBeklemeEtiket.Font = new Font("Segoe UI", 8.75F);
        lblBeklemeEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblBeklemeEtiket.Margin = new Padding(0, 0, 0, 2);
        lblBeklemeEtiket.Name = "lblBeklemeEtiket";
        lblBeklemeEtiket.Size = new Size(390, 18);
        lblBeklemeEtiket.Text = "Bekleme Süresi (gün)";

        numBekleme.BorderStyle = BorderStyle.FixedSingle;
        numBekleme.Margin = new Padding(0, 0, 0, 8);
        numBekleme.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
        numBekleme.Name = "numBekleme";
        numBekleme.Size = new Size(390, 28);

        lblIstisnaEtiket.AutoSize = false;
        lblIstisnaEtiket.Font = new Font("Segoe UI", 8.75F);
        lblIstisnaEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblIstisnaEtiket.Margin = new Padding(0, 0, 0, 2);
        lblIstisnaEtiket.Name = "lblIstisnaEtiket";
        lblIstisnaEtiket.Size = new Size(390, 18);
        lblIstisnaEtiket.Text = "İstisnalar (isteğe bağlı)";

        txtIstisna.BorderStyle = BorderStyle.FixedSingle;
        txtIstisna.Margin = new Padding(0, 0, 0, 8);
        txtIstisna.MaxLength = 500;
        txtIstisna.Multiline = true;
        txtIstisna.Name = "txtIstisna";
        txtIstisna.ScrollBars = ScrollBars.Vertical;
        txtIstisna.Size = new Size(390, 80);

        lblHata.AutoSize = false;
        lblHata.Font = new Font("Segoe UI", 8.75F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Margin = new Padding(0, 2, 0, 6);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(390, 36);

        pnlAlt.BackColor = Color.FromArgb(249, 250, 251);
        pnlAlt.Controls.Add(pnlButonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(440, 58);

        pnlButonlar.Dock = DockStyle.Fill;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Controls.Add(btnKaydet);
        pnlButonlar.Controls.Add(btnIptal);
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(24, 8, 24, 8);

        btnKaydet.Margin = new Padding(10, 0, 0, 0);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(120, 42);
        btnKaydet.Text = "Kaydet";

        btnIptal.Margin = new Padding(10, 0, 0, 0);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 42);
        btnIptal.Stil = ButonStili.Ikincil;
        btnIptal.Text = "Vazgeç";

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(440, 640);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "UrunTeminatiFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Teminat";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numLimit).EndInit();
        ((System.ComponentModel.ISupportInitialize)numKatilim).EndInit();
        ((System.ComponentModel.ISupportInitialize)numBekleme).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
