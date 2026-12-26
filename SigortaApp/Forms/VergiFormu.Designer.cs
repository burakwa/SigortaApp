#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class VergiFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblAd;
    private TextBox txtAd;
    private Label lblOran;
    private NumericUpDown numOran;
    private Label lblUrun;
    private ComboBox cmbUrun;
    private CheckBox chkAktif;
    private Label lblBaslangic;
    private DateTimePicker dtBaslangic;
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
        lblAd = new Label();
        txtAd = new TextBox();
        lblOran = new Label();
        numOran = new NumericUpDown();
        lblUrun = new Label();
        cmbUrun = new ComboBox();
        chkAktif = new CheckBox();
        lblBaslangic = new Label();
        dtBaslangic = new DateTimePicker();
        lblHata = new Label();
        pnlAlt = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnIptal = new YuvarlakButon();
        btnKaydet = new YuvarlakButon();
        pnlAlanlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numOran).BeginInit();
        pnlAlt.SuspendLayout();
        pnlButonlar.SuspendLayout();
        SuspendLayout();
        // 
        // pnlAlanlar
        // 
        pnlAlanlar.AutoScroll = true;
        pnlAlanlar.Controls.Add(lblBaslik);
        pnlAlanlar.Controls.Add(lblAlt);
        pnlAlanlar.Controls.Add(lblAd);
        pnlAlanlar.Controls.Add(txtAd);
        pnlAlanlar.Controls.Add(lblOran);
        pnlAlanlar.Controls.Add(numOran);
        pnlAlanlar.Controls.Add(lblUrun);
        pnlAlanlar.Controls.Add(cmbUrun);
        pnlAlanlar.Controls.Add(chkAktif);
        pnlAlanlar.Controls.Add(lblBaslangic);
        pnlAlanlar.Controls.Add(dtBaslangic);
        pnlAlanlar.Controls.Add(lblHata);
        pnlAlanlar.Dock = DockStyle.Fill;
        pnlAlanlar.FlowDirection = FlowDirection.TopDown;
        pnlAlanlar.Location = new Point(24, 24);
        pnlAlanlar.Name = "pnlAlanlar";
        pnlAlanlar.Size = new Size(552, 508);
        pnlAlanlar.TabIndex = 0;
        pnlAlanlar.WrapContents = false;
        // 
        // lblBaslik
        // 
        lblBaslik.Font = new Font("Segoe UI Semibold", 16F);
        lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblBaslik.Location = new Point(0, 0);
        lblBaslik.Margin = new Padding(0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(552, 38);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Vergi Tanımı Ekle";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblAlt
        // 
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Location = new Point(0, 38);
        lblAlt.Margin = new Padding(0, 0, 0, 10);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(552, 22);
        lblAlt.TabIndex = 1;
        lblAlt.Text = "Poliçe primine uygulanacak vergi veya katkı kalemini tanımlar.";
        lblAlt.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblAd
        // 
        lblAd.AutoSize = true;
        lblAd.Font = new Font("Segoe UI Semibold", 9.5F);
        lblAd.ForeColor = Color.FromArgb(51, 65, 85);
        lblAd.Location = new Point(0, 70);
        lblAd.Margin = new Padding(0, 0, 0, 4);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(62, 17);
        lblAd.TabIndex = 2;
        lblAd.Text = "Vergi Adı";
        // 
        // txtAd
        // 
        txtAd.Font = new Font("Segoe UI", 10F);
        txtAd.Location = new Point(0, 91);
        txtAd.Margin = new Padding(0, 0, 0, 8);
        txtAd.MaxLength = 80;
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(552, 25);
        txtAd.TabIndex = 3;
        // 
        // lblOran
        // 
        lblOran.AutoSize = true;
        lblOran.Font = new Font("Segoe UI Semibold", 9.5F);
        lblOran.ForeColor = Color.FromArgb(51, 65, 85);
        lblOran.Location = new Point(0, 124);
        lblOran.Margin = new Padding(0, 0, 0, 4);
        lblOran.Name = "lblOran";
        lblOran.Size = new Size(61, 17);
        lblOran.TabIndex = 4;
        lblOran.Text = "Oran (%)";
        // 
        // numOran
        // 
        numOran.DecimalPlaces = 2;
        numOran.Font = new Font("Segoe UI", 10F);
        numOran.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numOran.Location = new Point(0, 145);
        numOran.Margin = new Padding(0, 0, 0, 8);
        numOran.Name = "numOran";
        numOran.Size = new Size(160, 25);
        numOran.TabIndex = 5;
        // 
        // lblUrun
        // 
        lblUrun.AutoSize = true;
        lblUrun.Font = new Font("Segoe UI Semibold", 9.5F);
        lblUrun.ForeColor = Color.FromArgb(51, 65, 85);
        lblUrun.Location = new Point(0, 178);
        lblUrun.Margin = new Padding(0, 0, 0, 4);
        lblUrun.Name = "lblUrun";
        lblUrun.Size = new Size(137, 17);
        lblUrun.TabIndex = 6;
        lblUrun.Text = "Uygulanacak Kapsam";
        // 
        // cmbUrun
        // 
        cmbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbUrun.Font = new Font("Segoe UI", 10F);
        cmbUrun.FormattingEnabled = true;
        cmbUrun.Location = new Point(0, 199);
        cmbUrun.Margin = new Padding(0, 0, 0, 8);
        cmbUrun.Name = "cmbUrun";
        cmbUrun.Size = new Size(552, 25);
        cmbUrun.TabIndex = 7;
        // 
        // chkAktif
        // 
        chkAktif.AutoSize = true;
        chkAktif.Checked = true;
        chkAktif.CheckState = CheckState.Checked;
        chkAktif.Font = new Font("Segoe UI", 9.5F);
        chkAktif.ForeColor = Color.FromArgb(51, 65, 85);
        chkAktif.Location = new Point(0, 234);
        chkAktif.Margin = new Padding(0, 0, 0, 8);
        chkAktif.Name = "chkAktif";
        chkAktif.Size = new Size(52, 21);
        chkAktif.TabIndex = 8;
        chkAktif.Text = "Aktif";
        // 
        // lblBaslangic
        // 
        lblBaslangic.AutoSize = true;
        lblBaslangic.Font = new Font("Segoe UI Semibold", 9.5F);
        lblBaslangic.ForeColor = Color.FromArgb(51, 65, 85);
        lblBaslangic.Location = new Point(0, 263);
        lblBaslangic.Margin = new Padding(0, 0, 0, 4);
        lblBaslangic.Name = "lblBaslangic";
        lblBaslangic.Size = new Size(124, 17);
        lblBaslangic.TabIndex = 9;
        lblBaslangic.Text = "Geçerlilik Başlangıcı";
        // 
        // dtBaslangic
        // 
        dtBaslangic.Font = new Font("Segoe UI", 10F);
        dtBaslangic.Format = DateTimePickerFormat.Short;
        dtBaslangic.Location = new Point(0, 284);
        dtBaslangic.Margin = new Padding(0, 0, 0, 6);
        dtBaslangic.Name = "dtBaslangic";
        dtBaslangic.Size = new Size(260, 25);
        dtBaslangic.TabIndex = 10;
        // 
        // lblHata
        // 
        lblHata.Font = new Font("Segoe UI", 9F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Location = new Point(0, 315);
        lblHata.Margin = new Padding(0);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(552, 36);
        lblHata.TabIndex = 11;
        lblHata.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlAlt
        // 
        pnlAlt.BackColor = Color.FromArgb(245, 246, 248);
        pnlAlt.Controls.Add(pnlButonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Location = new Point(24, 532);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(552, 64);
        pnlAlt.TabIndex = 1;
        // 
        // pnlButonlar
        // 
        pnlButonlar.Controls.Add(btnIptal);
        pnlButonlar.Controls.Add(btnKaydet);
        pnlButonlar.Dock = DockStyle.Fill;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Location = new Point(0, 0);
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 12, 0, 10);
        pnlButonlar.Size = new Size(552, 64);
        pnlButonlar.TabIndex = 0;
        // 
        // btnIptal
        // 
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.FlatStyle = FlatStyle.Flat;
        btnIptal.Font = new Font("Segoe UI Semibold", 9.75F);
        btnIptal.Location = new Point(452, 12);
        btnIptal.Margin = new Padding(10, 0, 0, 0);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 42);
        btnIptal.Stil = ButonStili.Ikincil;
        btnIptal.TabIndex = 0;
        btnIptal.Text = "Vazgeç";
        btnIptal.UseVisualStyleBackColor = false;
        // 
        // btnKaydet
        // 
        btnKaydet.FlatStyle = FlatStyle.Flat;
        btnKaydet.Font = new Font("Segoe UI Semibold", 9.75F);
        btnKaydet.Location = new Point(302, 12);
        btnKaydet.Margin = new Padding(0);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(140, 42);
        btnKaydet.TabIndex = 1;
        btnKaydet.Text = "Kaydet";
        btnKaydet.UseVisualStyleBackColor = false;
        // 
        // VergiFormu
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(245, 246, 248);
        CancelButton = btnIptal;
        ClientSize = new Size(600, 620);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        KeyPreview = true;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(560, 540);
        Name = "VergiFormu";
        Padding = new Padding(24);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Vergi Tanımı";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numOran).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
