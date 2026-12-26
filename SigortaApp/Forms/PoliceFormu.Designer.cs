#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class PoliceFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblMusteriEtiket;
    private ComboBox cmbMusteri;
    private Label lblUrunEtiket;
    private ComboBox cmbUrun;
    private Label lblPoliceNoEtiket;
    private TextBox txtPoliceNo;
    private TableLayoutPanel tlpTarihler;
    private Label lblBaslangicEtiket;
    private Label lblBitisEtiket;
    private DateTimePicker dtBaslangic;
    private DateTimePicker dtBitis;
    private CheckBox chkTeklif;
    private TableLayoutPanel tlpTarife;
    private Label lblTarifeGrupEtiket;
    private ComboBox cmbTarifeGrubu;
    private YuvarlakButon btnHesapla;
    private Label lblTarifeSonuc;
    private Label lblNetEtiket;
    private NumericUpDown numPrim;
    private Label lblVergiEtiket;
    private Label lblVergi;
    private Label lblVergiDetay;
    private Label lblToplamEtiket;
    private Label lblToplam;
    private Label lblTaksitEtiket;
    private NumericUpDown numTaksit;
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
        lblMusteriEtiket = new Label();
        cmbMusteri = new ComboBox();
        lblUrunEtiket = new Label();
        cmbUrun = new ComboBox();
        lblPoliceNoEtiket = new Label();
        txtPoliceNo = new TextBox();
        tlpTarihler = new TableLayoutPanel();
        lblBaslangicEtiket = new Label();
        lblBitisEtiket = new Label();
        dtBaslangic = new DateTimePicker();
        dtBitis = new DateTimePicker();
        chkTeklif = new CheckBox();
        tlpTarife = new TableLayoutPanel();
        lblTarifeGrupEtiket = new Label();
        cmbTarifeGrubu = new ComboBox();
        btnHesapla = new YuvarlakButon();
        lblTarifeSonuc = new Label();
        lblNetEtiket = new Label();
        numPrim = new NumericUpDown();
        lblVergiEtiket = new Label();
        lblVergi = new Label();
        lblVergiDetay = new Label();
        lblToplamEtiket = new Label();
        lblToplam = new Label();
        lblTaksitEtiket = new Label();
        numTaksit = new NumericUpDown();
        lblHata = new Label();
        pnlAlt = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnKaydet = new YuvarlakButon();
        btnIptal = new YuvarlakButon();
        pnlAlanlar.SuspendLayout();
        tlpTarihler.SuspendLayout();
        tlpTarife.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPrim).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numTaksit).BeginInit();
        pnlAlt.SuspendLayout();
        pnlButonlar.SuspendLayout();
        SuspendLayout();

        pnlAlanlar.AutoScroll = true;
        pnlAlanlar.BackColor = Color.White;
        pnlAlanlar.Controls.Add(lblBaslik);
        pnlAlanlar.Controls.Add(lblAlt);
        pnlAlanlar.Controls.Add(lblMusteriEtiket);
        pnlAlanlar.Controls.Add(cmbMusteri);
        pnlAlanlar.Controls.Add(lblUrunEtiket);
        pnlAlanlar.Controls.Add(cmbUrun);
        pnlAlanlar.Controls.Add(lblPoliceNoEtiket);
        pnlAlanlar.Controls.Add(txtPoliceNo);
        pnlAlanlar.Controls.Add(tlpTarihler);
        pnlAlanlar.Controls.Add(chkTeklif);
        pnlAlanlar.Controls.Add(tlpTarife);
        pnlAlanlar.Controls.Add(lblTarifeSonuc);
        pnlAlanlar.Controls.Add(lblNetEtiket);
        pnlAlanlar.Controls.Add(numPrim);
        pnlAlanlar.Controls.Add(lblVergiEtiket);
        pnlAlanlar.Controls.Add(lblVergi);
        pnlAlanlar.Controls.Add(lblVergiDetay);
        pnlAlanlar.Controls.Add(lblToplamEtiket);
        pnlAlanlar.Controls.Add(lblToplam);
        pnlAlanlar.Controls.Add(lblTaksitEtiket);
        pnlAlanlar.Controls.Add(numTaksit);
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
        lblBaslik.Size = new Size(410, 38);

        lblAlt.AutoSize = false;
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Margin = new Padding(0, 0, 0, 12);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(410, 20);

        lblMusteriEtiket.AutoSize = false;
        lblMusteriEtiket.Font = new Font("Segoe UI", 8.75F);
        lblMusteriEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblMusteriEtiket.Margin = new Padding(0, 0, 0, 2);
        lblMusteriEtiket.Name = "lblMusteriEtiket";
        lblMusteriEtiket.Size = new Size(410, 18);
        lblMusteriEtiket.Text = "Müşteri";

        cmbMusteri.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        cmbMusteri.AutoCompleteSource = AutoCompleteSource.ListItems;
        cmbMusteri.DisplayMember = "Gorunum";
        cmbMusteri.DropDownStyle = ComboBoxStyle.DropDown;
        cmbMusteri.Margin = new Padding(0, 0, 0, 8);
        cmbMusteri.Name = "cmbMusteri";
        cmbMusteri.Size = new Size(410, 28);
        cmbMusteri.ValueMember = "Id";

        lblUrunEtiket.AutoSize = false;
        lblUrunEtiket.Font = new Font("Segoe UI", 8.75F);
        lblUrunEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblUrunEtiket.Margin = new Padding(0, 0, 0, 2);
        lblUrunEtiket.Name = "lblUrunEtiket";
        lblUrunEtiket.Size = new Size(410, 18);
        lblUrunEtiket.Text = "Ürün";

        cmbUrun.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        cmbUrun.AutoCompleteSource = AutoCompleteSource.ListItems;
        cmbUrun.DisplayMember = "Gorunum";
        cmbUrun.DropDownStyle = ComboBoxStyle.DropDown;
        cmbUrun.Margin = new Padding(0, 0, 0, 8);
        cmbUrun.Name = "cmbUrun";
        cmbUrun.Size = new Size(410, 28);
        cmbUrun.ValueMember = "Id";

        lblPoliceNoEtiket.AutoSize = false;
        lblPoliceNoEtiket.Font = new Font("Segoe UI", 8.75F);
        lblPoliceNoEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblPoliceNoEtiket.Margin = new Padding(0, 0, 0, 2);
        lblPoliceNoEtiket.Name = "lblPoliceNoEtiket";
        lblPoliceNoEtiket.Size = new Size(410, 18);
        lblPoliceNoEtiket.Text = "Poliçe No";

        txtPoliceNo.BorderStyle = BorderStyle.FixedSingle;
        txtPoliceNo.Margin = new Padding(0, 0, 0, 8);
        txtPoliceNo.MaxLength = 30;
        txtPoliceNo.Name = "txtPoliceNo";
        txtPoliceNo.Size = new Size(410, 28);

        tlpTarihler.ColumnCount = 2;
        tlpTarihler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpTarihler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpTarihler.Controls.Add(lblBaslangicEtiket, 0, 0);
        tlpTarihler.Controls.Add(lblBitisEtiket, 1, 0);
        tlpTarihler.Controls.Add(dtBaslangic, 0, 1);
        tlpTarihler.Controls.Add(dtBitis, 1, 1);
        tlpTarihler.Margin = new Padding(0, 0, 0, 6);
        tlpTarihler.Name = "tlpTarihler";
        tlpTarihler.RowCount = 2;
        tlpTarihler.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tlpTarihler.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        tlpTarihler.Size = new Size(410, 56);

        lblBaslangicEtiket.Dock = DockStyle.Fill;
        lblBaslangicEtiket.Font = new Font("Segoe UI", 8.75F);
        lblBaslangicEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblBaslangicEtiket.Margin = new Padding(0);
        lblBaslangicEtiket.Name = "lblBaslangicEtiket";
        lblBaslangicEtiket.Text = "Başlangıç Tarihi";

        lblBitisEtiket.Dock = DockStyle.Fill;
        lblBitisEtiket.Font = new Font("Segoe UI", 8.75F);
        lblBitisEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblBitisEtiket.Margin = new Padding(0);
        lblBitisEtiket.Name = "lblBitisEtiket";
        lblBitisEtiket.Text = "Bitiş Tarihi";

        dtBaslangic.Dock = DockStyle.Fill;
        dtBaslangic.Format = DateTimePickerFormat.Short;
        dtBaslangic.Margin = new Padding(0, 4, 6, 0);
        dtBaslangic.Name = "dtBaslangic";
        dtBaslangic.Value = new DateTime(2026, 12, 23, 0, 0, 0, 0);

        dtBitis.Dock = DockStyle.Fill;
        dtBitis.Format = DateTimePickerFormat.Short;
        dtBitis.Margin = new Padding(6, 4, 0, 0);
        dtBitis.Name = "dtBitis";
        dtBitis.Value = new DateTime(2027, 12, 23, 0, 0, 0, 0);

        chkTeklif.AutoSize = true;
        chkTeklif.ForeColor = Color.FromArgb(17, 24, 39);
        chkTeklif.Margin = new Padding(0, 0, 0, 6);
        chkTeklif.Name = "chkTeklif";
        chkTeklif.Text = "Teklif olarak kaydet";

        tlpTarife.ColumnCount = 2;
        tlpTarife.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        tlpTarife.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        tlpTarife.Controls.Add(lblTarifeGrupEtiket, 0, 0);
        tlpTarife.Controls.Add(cmbTarifeGrubu, 0, 1);
        tlpTarife.Controls.Add(btnHesapla, 1, 1);
        tlpTarife.Margin = new Padding(0, 0, 0, 6);
        tlpTarife.Name = "tlpTarife";
        tlpTarife.RowCount = 2;
        tlpTarife.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tlpTarife.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tlpTarife.Size = new Size(410, 62);

        lblTarifeGrupEtiket.Dock = DockStyle.Fill;
        lblTarifeGrupEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTarifeGrupEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTarifeGrupEtiket.Margin = new Padding(0);
        lblTarifeGrupEtiket.Name = "lblTarifeGrupEtiket";
        lblTarifeGrupEtiket.Text = "Tarife Grubu";

        cmbTarifeGrubu.Dock = DockStyle.Fill;
        cmbTarifeGrubu.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTarifeGrubu.Items.AddRange(new object[] { "Bireysel", "Aile", "Kurumsal" });
        cmbTarifeGrubu.Margin = new Padding(0, 4, 6, 0);
        cmbTarifeGrubu.Name = "cmbTarifeGrubu";

        btnHesapla.Dock = DockStyle.Fill;
        btnHesapla.Margin = new Padding(6, 0, 0, 0);
        btnHesapla.Name = "btnHesapla";
        btnHesapla.Stil = ButonStili.Ikincil;
        btnHesapla.Text = "Tarifeden Hesapla";

        lblTarifeSonuc.AutoSize = false;
        lblTarifeSonuc.Font = new Font("Segoe UI", 8.75F);
        lblTarifeSonuc.ForeColor = Color.FromArgb(100, 116, 139);
        lblTarifeSonuc.Margin = new Padding(0, 0, 0, 4);
        lblTarifeSonuc.Name = "lblTarifeSonuc";
        lblTarifeSonuc.Size = new Size(410, 36);
        lblTarifeSonuc.Text = "Tarifeden hesaplamak için müşteri ve ürün seçip butona basın.";

        lblNetEtiket.AutoSize = false;
        lblNetEtiket.Font = new Font("Segoe UI", 8.75F);
        lblNetEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblNetEtiket.Margin = new Padding(0, 0, 0, 2);
        lblNetEtiket.Name = "lblNetEtiket";
        lblNetEtiket.Size = new Size(410, 18);
        lblNetEtiket.Text = "Net Prim (₺)";

        numPrim.BorderStyle = BorderStyle.FixedSingle;
        numPrim.DecimalPlaces = 2;
        numPrim.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        numPrim.Margin = new Padding(0, 0, 0, 8);
        numPrim.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numPrim.Name = "numPrim";
        numPrim.Size = new Size(410, 28);
        numPrim.ThousandsSeparator = true;

        lblVergiEtiket.AutoSize = false;
        lblVergiEtiket.Font = new Font("Segoe UI", 8.75F);
        lblVergiEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblVergiEtiket.Margin = new Padding(0, 0, 0, 2);
        lblVergiEtiket.Name = "lblVergiEtiket";
        lblVergiEtiket.Size = new Size(410, 18);
        lblVergiEtiket.Text = "Vergi (₺)";

        lblVergi.AutoSize = false;
        lblVergi.Font = new Font("Segoe UI Semibold", 10F);
        lblVergi.ForeColor = Color.FromArgb(17, 24, 39);
        lblVergi.Margin = new Padding(0, 0, 0, 2);
        lblVergi.Name = "lblVergi";
        lblVergi.Size = new Size(410, 24);
        lblVergi.Text = "0,00 ₺";

        lblVergiDetay.AutoSize = false;
        lblVergiDetay.Font = new Font("Segoe UI", 8.25F);
        lblVergiDetay.ForeColor = Color.FromArgb(100, 116, 139);
        lblVergiDetay.Margin = new Padding(0, 0, 0, 4);
        lblVergiDetay.Name = "lblVergiDetay";
        lblVergiDetay.Size = new Size(410, 18);

        lblToplamEtiket.AutoSize = false;
        lblToplamEtiket.Font = new Font("Segoe UI", 8.75F);
        lblToplamEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblToplamEtiket.Margin = new Padding(0, 0, 0, 2);
        lblToplamEtiket.Name = "lblToplamEtiket";
        lblToplamEtiket.Size = new Size(410, 18);
        lblToplamEtiket.Text = "Toplam Prim (₺)";

        lblToplam.AutoSize = false;
        lblToplam.Font = new Font("Segoe UI Semibold", 14F);
        lblToplam.ForeColor = Color.FromArgb(37, 99, 235);
        lblToplam.Margin = new Padding(0, 0, 0, 8);
        lblToplam.Name = "lblToplam";
        lblToplam.Size = new Size(410, 30);
        lblToplam.Text = "0,00 ₺";

        lblTaksitEtiket.AutoSize = false;
        lblTaksitEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTaksitEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTaksitEtiket.Margin = new Padding(0, 0, 0, 2);
        lblTaksitEtiket.Name = "lblTaksitEtiket";
        lblTaksitEtiket.Size = new Size(410, 18);
        lblTaksitEtiket.Text = "Taksit Sayısı (1 – 12)";

        numTaksit.BorderStyle = BorderStyle.FixedSingle;
        numTaksit.Location = new Point(0, 0);
        numTaksit.Margin = new Padding(0, 0, 0, 8);
        numTaksit.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
        numTaksit.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numTaksit.Name = "numTaksit";
        numTaksit.Size = new Size(410, 28);
        numTaksit.Value = new decimal(new int[] { 1, 0, 0, 0 });

        lblHata.AutoSize = false;
        lblHata.Font = new Font("Segoe UI", 8.75F);
        lblHata.ForeColor = Color.FromArgb(220, 38, 38);
        lblHata.Margin = new Padding(0, 2, 0, 6);
        lblHata.Name = "lblHata";
        lblHata.Size = new Size(410, 36);

        pnlAlt.BackColor = Color.FromArgb(249, 250, 251);
        pnlAlt.Controls.Add(pnlButonlar);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(480, 58);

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
        ClientSize = new Size(480, 800);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PoliceFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Poliçe";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        tlpTarihler.ResumeLayout(false);
        tlpTarihler.PerformLayout();
        tlpTarife.ResumeLayout(false);
        tlpTarife.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numPrim).EndInit();
        ((System.ComponentModel.ISupportInitialize)numTaksit).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
