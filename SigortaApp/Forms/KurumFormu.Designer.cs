#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class KurumFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblAdEtiket;
    private TextBox txtAd;
    private Label lblTurEtiket;
    private ComboBox cmbTur;
    private Label lblSehirEtiket;
    private TextBox txtSehir;
    private Label lblTelefonEtiket;
    private TextBox txtTelefon;
    private Label lblIndirimEtiket;
    private NumericUpDown numIndirim;
    private Label lblBaslangicEtiket;
    private DateTimePicker dtBaslangic;
    private Label lblBitisEtiket;
    private DateTimePicker dtBitis;
    private CheckBox chkAktif;
    private Label lblNotlarEtiket;
    private TextBox txtNotlar;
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
        lblAdEtiket = new Label();
        txtAd = new TextBox();
        lblTurEtiket = new Label();
        cmbTur = new ComboBox();
        lblSehirEtiket = new Label();
        txtSehir = new TextBox();
        lblTelefonEtiket = new Label();
        txtTelefon = new TextBox();
        lblIndirimEtiket = new Label();
        numIndirim = new NumericUpDown();
        lblBaslangicEtiket = new Label();
        dtBaslangic = new DateTimePicker();
        lblBitisEtiket = new Label();
        dtBitis = new DateTimePicker();
        chkAktif = new CheckBox();
        lblNotlarEtiket = new Label();
        txtNotlar = new TextBox();
        lblHata = new Label();
        pnlAlt = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnKaydet = new YuvarlakButon();
        btnIptal = new YuvarlakButon();
        pnlAlanlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numIndirim).BeginInit();
        pnlAlt.SuspendLayout();
        pnlButonlar.SuspendLayout();
        SuspendLayout();
        // 
        // pnlAlanlar
        // 
        pnlAlanlar.AutoScroll = true;
        pnlAlanlar.BackColor = Color.White;
        pnlAlanlar.Controls.Add(lblBaslik);
        pnlAlanlar.Controls.Add(lblAlt);
        pnlAlanlar.Controls.Add(lblAdEtiket);
        pnlAlanlar.Controls.Add(txtAd);
        pnlAlanlar.Controls.Add(lblTurEtiket);
        pnlAlanlar.Controls.Add(cmbTur);
        pnlAlanlar.Controls.Add(lblSehirEtiket);
        pnlAlanlar.Controls.Add(txtSehir);
        pnlAlanlar.Controls.Add(lblTelefonEtiket);
        pnlAlanlar.Controls.Add(txtTelefon);
        pnlAlanlar.Controls.Add(lblIndirimEtiket);
        pnlAlanlar.Controls.Add(numIndirim);
        pnlAlanlar.Controls.Add(lblBaslangicEtiket);
        pnlAlanlar.Controls.Add(dtBaslangic);
        pnlAlanlar.Controls.Add(lblBitisEtiket);
        pnlAlanlar.Controls.Add(dtBitis);
        pnlAlanlar.Controls.Add(chkAktif);
        pnlAlanlar.Controls.Add(lblNotlarEtiket);
        pnlAlanlar.Controls.Add(txtNotlar);
        pnlAlanlar.Controls.Add(lblHata);
        pnlAlanlar.Dock = DockStyle.Fill;
        pnlAlanlar.FlowDirection = FlowDirection.TopDown;
        pnlAlanlar.Location = new Point(0, 0);
        pnlAlanlar.Name = "pnlAlanlar";
        pnlAlanlar.Padding = new Padding(24, 18, 24, 8);
        pnlAlanlar.Size = new Size(480, 682);
        pnlAlanlar.TabIndex = 0;
        pnlAlanlar.WrapContents = false;
        // 
        // lblBaslik
        // 
        lblBaslik.Font = new Font("Segoe UI Semibold", 18F);
        lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblBaslik.Location = new Point(24, 18);
        lblBaslik.Margin = new Padding(0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(410, 38);
        lblBaslik.TabIndex = 0;
        // 
        // lblAlt
        // 
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Location = new Point(24, 56);
        lblAlt.Margin = new Padding(0, 0, 0, 12);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(410, 20);
        lblAlt.TabIndex = 1;
        // 
        // lblAdEtiket
        // 
        lblAdEtiket.Font = new Font("Segoe UI", 8.75F);
        lblAdEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblAdEtiket.Location = new Point(24, 88);
        lblAdEtiket.Margin = new Padding(0, 0, 0, 2);
        lblAdEtiket.Name = "lblAdEtiket";
        lblAdEtiket.Size = new Size(410, 18);
        lblAdEtiket.TabIndex = 2;
        lblAdEtiket.Text = "Kurum Adı";
        // 
        // txtAd
        // 
        txtAd.BorderStyle = BorderStyle.FixedSingle;
        txtAd.Location = new Point(24, 108);
        txtAd.Margin = new Padding(0, 0, 0, 8);
        txtAd.MaxLength = 150;
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(410, 25);
        txtAd.TabIndex = 3;
        // 
        // lblTurEtiket
        // 
        lblTurEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTurEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTurEtiket.Location = new Point(24, 141);
        lblTurEtiket.Margin = new Padding(0, 0, 0, 2);
        lblTurEtiket.Name = "lblTurEtiket";
        lblTurEtiket.Size = new Size(410, 18);
        lblTurEtiket.TabIndex = 4;
        lblTurEtiket.Text = "Kurum Türü";
        // 
        // cmbTur
        // 
        cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTur.Items.AddRange(new object[] { "Hastane", "Tıp Merkezi", "Poliklinik", "Laboratuvar", "Görüntüleme Merkezi", "Eczane", "Diğer" });
        cmbTur.Location = new Point(24, 161);
        cmbTur.Margin = new Padding(0, 0, 0, 8);
        cmbTur.Name = "cmbTur";
        cmbTur.Size = new Size(410, 25);
        cmbTur.TabIndex = 5;
        // 
        // lblSehirEtiket
        // 
        lblSehirEtiket.Font = new Font("Segoe UI", 8.75F);
        lblSehirEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblSehirEtiket.Location = new Point(24, 192);
        lblSehirEtiket.Margin = new Padding(0, 0, 0, 2);
        lblSehirEtiket.Name = "lblSehirEtiket";
        lblSehirEtiket.Size = new Size(410, 18);
        lblSehirEtiket.TabIndex = 6;
        lblSehirEtiket.Text = "Şehir";
        // 
        // txtSehir
        // 
        txtSehir.BorderStyle = BorderStyle.FixedSingle;
        txtSehir.Location = new Point(24, 212);
        txtSehir.Margin = new Padding(0, 0, 0, 8);
        txtSehir.MaxLength = 60;
        txtSehir.Name = "txtSehir";
        txtSehir.Size = new Size(410, 25);
        txtSehir.TabIndex = 7;
        // 
        // lblTelefonEtiket
        // 
        lblTelefonEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTelefonEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTelefonEtiket.Location = new Point(24, 245);
        lblTelefonEtiket.Margin = new Padding(0, 0, 0, 2);
        lblTelefonEtiket.Name = "lblTelefonEtiket";
        lblTelefonEtiket.Size = new Size(410, 18);
        lblTelefonEtiket.TabIndex = 8;
        lblTelefonEtiket.Text = "Telefon";
        // 
        // txtTelefon
        // 
        txtTelefon.BorderStyle = BorderStyle.FixedSingle;
        txtTelefon.Location = new Point(24, 265);
        txtTelefon.Margin = new Padding(0, 0, 0, 8);
        txtTelefon.MaxLength = 20;
        txtTelefon.Name = "txtTelefon";
        txtTelefon.Size = new Size(410, 25);
        txtTelefon.TabIndex = 9;
        // 
        // lblIndirimEtiket
        // 
        lblIndirimEtiket.Font = new Font("Segoe UI", 8.75F);
        lblIndirimEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblIndirimEtiket.Location = new Point(24, 298);
        lblIndirimEtiket.Margin = new Padding(0, 0, 0, 2);
        lblIndirimEtiket.Name = "lblIndirimEtiket";
        lblIndirimEtiket.Size = new Size(410, 18);
        lblIndirimEtiket.TabIndex = 10;
        lblIndirimEtiket.Text = "Anlaşma İndirimi (%)";
        // 
        // numIndirim
        // 
        numIndirim.BorderStyle = BorderStyle.FixedSingle;
        numIndirim.DecimalPlaces = 2;
        numIndirim.Location = new Point(24, 318);
        numIndirim.Margin = new Padding(0, 0, 0, 8);
        numIndirim.Name = "numIndirim";
        numIndirim.Size = new Size(410, 25);
        numIndirim.TabIndex = 11;
        // 
        // lblBaslangicEtiket
        // 
        lblBaslangicEtiket.Font = new Font("Segoe UI", 8.75F);
        lblBaslangicEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblBaslangicEtiket.Location = new Point(24, 351);
        lblBaslangicEtiket.Margin = new Padding(0, 0, 0, 2);
        lblBaslangicEtiket.Name = "lblBaslangicEtiket";
        lblBaslangicEtiket.Size = new Size(410, 18);
        lblBaslangicEtiket.TabIndex = 12;
        lblBaslangicEtiket.Text = "Sözleşme Başlangıcı";
        // 
        // dtBaslangic
        // 
        dtBaslangic.Format = DateTimePickerFormat.Short;
        dtBaslangic.Location = new Point(24, 371);
        dtBaslangic.Margin = new Padding(0, 0, 0, 8);
        dtBaslangic.Name = "dtBaslangic";
        dtBaslangic.Size = new Size(410, 25);
        dtBaslangic.TabIndex = 13;
        // 
        // lblBitisEtiket
        // 
        lblBitisEtiket.Font = new Font("Segoe UI", 8.75F);
        lblBitisEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblBitisEtiket.Location = new Point(24, 404);
        lblBitisEtiket.Margin = new Padding(0, 0, 0, 2);
        lblBitisEtiket.Name = "lblBitisEtiket";
        lblBitisEtiket.Size = new Size(410, 18);
        lblBitisEtiket.TabIndex = 14;
        lblBitisEtiket.Text = "Sözleşme Bitişi (boş bırakılırsa süresiz)";
        // 
        // dtBitis
        // 
        dtBitis.Format = DateTimePickerFormat.Short;
        dtBitis.Location = new Point(24, 424);
        dtBitis.Margin = new Padding(0, 0, 0, 8);
        dtBitis.Name = "dtBitis";
        dtBitis.ShowCheckBox = true;
        dtBitis.Size = new Size(410, 25);
        dtBitis.TabIndex = 15;
        // 
        // chkAktif
        // 
        chkAktif.Font = new Font("Segoe UI", 9.75F);
        chkAktif.ForeColor = Color.FromArgb(17, 24, 39);
        chkAktif.Location = new Point(24, 459);
        chkAktif.Margin = new Padding(0, 2, 0, 8);
        chkAktif.Name = "chkAktif";
        chkAktif.Size = new Size(410, 24);
        chkAktif.TabIndex = 16;
        chkAktif.Text = "Aktif (yeni provizyonlarda seçilebilir)";
        chkAktif.UseVisualStyleBackColor = true;
        // 
        // lblNotlarEtiket
        // 
        lblNotlarEtiket.Font = new Font("Segoe UI", 8.75F);
        lblNotlarEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblNotlarEtiket.Location = new Point(24, 491);
        lblNotlarEtiket.Margin = new Padding(0, 0, 0, 2);
        lblNotlarEtiket.Name = "lblNotlarEtiket";
        lblNotlarEtiket.Size = new Size(410, 18);
        lblNotlarEtiket.TabIndex = 17;
        lblNotlarEtiket.Text = "Notlar";
        // 
        // txtNotlar
        // 
        txtNotlar.BorderStyle = BorderStyle.FixedSingle;
        txtNotlar.Location = new Point(24, 511);
        txtNotlar.Margin = new Padding(0, 0, 0, 8);
        txtNotlar.MaxLength = 500;
        txtNotlar.Multiline = true;
        txtNotlar.Name = "txtNotlar";
        txtNotlar.ScrollBars = ScrollBars.Vertical;
        txtNotlar.Size = new Size(410, 70);
        txtNotlar.TabIndex = 18;
        // 
        // lblHata
        // 
        lblHata.Font = new Font("Segoe UI", 8.75F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Location = new Point(24, 591);
        lblHata.Margin = new Padding(0, 2, 0, 6);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(410, 36);
        lblHata.TabIndex = 19;
        // 
        // pnlAlt
        // 
        pnlAlt.BackColor = Color.FromArgb(249, 250, 251);
        pnlAlt.Controls.Add(pnlButonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Location = new Point(0, 682);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(480, 58);
        pnlAlt.TabIndex = 1;
        // 
        // pnlButonlar
        // 
        pnlButonlar.Controls.Add(btnKaydet);
        pnlButonlar.Controls.Add(btnIptal);
        pnlButonlar.Dock = DockStyle.Fill;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Location = new Point(0, 0);
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(24, 8, 24, 8);
        pnlButonlar.Size = new Size(480, 58);
        pnlButonlar.TabIndex = 0;
        // 
        // btnKaydet
        // 
        btnKaydet.FlatStyle = FlatStyle.Flat;
        btnKaydet.Font = new Font("Segoe UI Semibold", 9.75F);
        btnKaydet.Location = new Point(312, 8);
        btnKaydet.Margin = new Padding(10, 0, 0, 0);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(120, 42);
        btnKaydet.TabIndex = 0;
        btnKaydet.Text = "Kaydet";
        btnKaydet.UseVisualStyleBackColor = false;
        // 
        // btnIptal
        // 
        btnIptal.FlatStyle = FlatStyle.Flat;
        btnIptal.Font = new Font("Segoe UI Semibold", 9.75F);
        btnIptal.Location = new Point(202, 8);
        btnIptal.Margin = new Padding(10, 0, 0, 0);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 42);
        btnIptal.Stil = ButonStili.Ikincil;
        btnIptal.TabIndex = 1;
        btnIptal.Text = "Vazgeç";
        btnIptal.UseVisualStyleBackColor = false;
        // 
        // KurumFormu
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(480, 740);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "KurumFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Kurum";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numIndirim).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
