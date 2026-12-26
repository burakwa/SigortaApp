#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class ProvizyonFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Label lblPoliceEtiket;
    private ComboBox cmbPolice;
    private TextBox txtPolice;
    private Label lblDonem;
    private Label lblTeminatEtiket;
    private ComboBox cmbTeminat;
    private Label lblTeminatBilgi;
    private Label lblKurumEtiket;
    private ComboBox cmbKurum;
    private Panel pnlTarihler;
    private Label lblTalepEtiket;
    private DateTimePicker dtTalep;
    private Label lblGecerlilikEtiket;
    private DateTimePicker dtGecerlilik;
    private Label lblTahminiEtiket;
    private NumericUpDown numTahmini;
    private Panel pnlKarar;
    private Label lblDurumEtiket;
    private ComboBox cmbDurum;
    private Label lblOnaylananEtiket;
    private NumericUpDown numOnaylanan;
    private Label lblAciklamaEtiket;
    private TextBox txtAciklama;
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
        lblPoliceEtiket = new Label();
        cmbPolice = new ComboBox();
        txtPolice = new TextBox();
        lblDonem = new Label();
        lblTeminatEtiket = new Label();
        cmbTeminat = new ComboBox();
        lblTeminatBilgi = new Label();
        lblKurumEtiket = new Label();
        cmbKurum = new ComboBox();
        pnlTarihler = new Panel();
        lblTalepEtiket = new Label();
        dtTalep = new DateTimePicker();
        lblGecerlilikEtiket = new Label();
        dtGecerlilik = new DateTimePicker();
        lblTahminiEtiket = new Label();
        numTahmini = new NumericUpDown();
        pnlKarar = new Panel();
        lblDurumEtiket = new Label();
        cmbDurum = new ComboBox();
        lblOnaylananEtiket = new Label();
        numOnaylanan = new NumericUpDown();
        lblAciklamaEtiket = new Label();
        txtAciklama = new TextBox();
        lblHata = new Label();
        pnlAlt = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnKaydet = new YuvarlakButon();
        btnIptal = new YuvarlakButon();
        pnlAlanlar.SuspendLayout();
        pnlTarihler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numTahmini).BeginInit();
        pnlKarar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numOnaylanan).BeginInit();
        pnlAlt.SuspendLayout();
        pnlButonlar.SuspendLayout();
        SuspendLayout();

        pnlAlanlar.AutoScroll = true;
        pnlAlanlar.BackColor = Color.White;
        pnlAlanlar.Controls.Add(lblBaslik);
        pnlAlanlar.Controls.Add(lblAlt);
        pnlAlanlar.Controls.Add(lblPoliceEtiket);
        pnlAlanlar.Controls.Add(cmbPolice);
        pnlAlanlar.Controls.Add(txtPolice);
        pnlAlanlar.Controls.Add(lblDonem);
        pnlAlanlar.Controls.Add(lblTeminatEtiket);
        pnlAlanlar.Controls.Add(cmbTeminat);
        pnlAlanlar.Controls.Add(lblTeminatBilgi);
        pnlAlanlar.Controls.Add(lblKurumEtiket);
        pnlAlanlar.Controls.Add(cmbKurum);
        pnlAlanlar.Controls.Add(pnlTarihler);
        pnlAlanlar.Controls.Add(lblTahminiEtiket);
        pnlAlanlar.Controls.Add(numTahmini);
        pnlAlanlar.Controls.Add(pnlKarar);
        pnlAlanlar.Controls.Add(lblAciklamaEtiket);
        pnlAlanlar.Controls.Add(txtAciklama);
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

        lblPoliceEtiket.AutoSize = false;
        lblPoliceEtiket.Font = new Font("Segoe UI", 8.75F);
        lblPoliceEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblPoliceEtiket.Margin = new Padding(0, 0, 0, 2);
        lblPoliceEtiket.Name = "lblPoliceEtiket";
        lblPoliceEtiket.Size = new Size(410, 18);
        lblPoliceEtiket.Text = "Poliçe";

        cmbPolice.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        cmbPolice.AutoCompleteSource = AutoCompleteSource.ListItems;
        cmbPolice.DisplayMember = "Gorunum";
        cmbPolice.DropDownStyle = ComboBoxStyle.DropDown;
        cmbPolice.Margin = new Padding(0, 0, 0, 4);
        cmbPolice.Name = "cmbPolice";
        cmbPolice.Size = new Size(410, 28);
        cmbPolice.ValueMember = "Id";

        txtPolice.BorderStyle = BorderStyle.FixedSingle;
        txtPolice.Margin = new Padding(0, 0, 0, 8);
        txtPolice.Name = "txtPolice";
        txtPolice.ReadOnly = true;
        txtPolice.Size = new Size(410, 28);

        lblDonem.AutoSize = false;
        lblDonem.Font = new Font("Segoe UI", 8.75F);
        lblDonem.ForeColor = Color.FromArgb(100, 116, 139);
        lblDonem.Margin = new Padding(0, 0, 0, 6);
        lblDonem.Name = "lblDonem";
        lblDonem.Size = new Size(410, 20);

        lblTeminatEtiket.AutoSize = false;
        lblTeminatEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTeminatEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTeminatEtiket.Margin = new Padding(0, 0, 0, 2);
        lblTeminatEtiket.Name = "lblTeminatEtiket";
        lblTeminatEtiket.Size = new Size(410, 18);
        lblTeminatEtiket.Text = "Teminat";

        cmbTeminat.DisplayMember = "Gorunum";
        cmbTeminat.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTeminat.Margin = new Padding(0, 0, 0, 4);
        cmbTeminat.Name = "cmbTeminat";
        cmbTeminat.Size = new Size(410, 28);
        cmbTeminat.ValueMember = "Id";

        lblTeminatBilgi.AutoSize = false;
        lblTeminatBilgi.Font = new Font("Segoe UI", 8.25F);
        lblTeminatBilgi.ForeColor = Color.FromArgb(100, 116, 139);
        lblTeminatBilgi.Margin = new Padding(0, 0, 0, 6);
        lblTeminatBilgi.Name = "lblTeminatBilgi";
        lblTeminatBilgi.Size = new Size(410, 32);

        lblKurumEtiket.AutoSize = false;
        lblKurumEtiket.Font = new Font("Segoe UI", 8.75F);
        lblKurumEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblKurumEtiket.Margin = new Padding(0, 0, 0, 2);
        lblKurumEtiket.Name = "lblKurumEtiket";
        lblKurumEtiket.Size = new Size(410, 18);
        lblKurumEtiket.Text = "Anlaşmalı Kurum";

        cmbKurum.DisplayMember = "Gorunum";
        cmbKurum.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKurum.Margin = new Padding(0, 0, 0, 8);
        cmbKurum.Name = "cmbKurum";
        cmbKurum.Size = new Size(410, 28);
        cmbKurum.ValueMember = "Id";

        pnlTarihler.BackColor = Color.White;
        pnlTarihler.Controls.Add(dtTalep);
        pnlTarihler.Controls.Add(lblTalepEtiket);
        pnlTarihler.Controls.Add(dtGecerlilik);
        pnlTarihler.Controls.Add(lblGecerlilikEtiket);
        pnlTarihler.Margin = new Padding(0, 0, 0, 8);
        pnlTarihler.Name = "pnlTarihler";
        pnlTarihler.Size = new Size(410, 48);

        lblTalepEtiket.AutoSize = false;
        lblTalepEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTalepEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTalepEtiket.Location = new Point(0, 0);
        lblTalepEtiket.Name = "lblTalepEtiket";
        lblTalepEtiket.Size = new Size(190, 18);
        lblTalepEtiket.Text = "Talep Tarihi";

        dtTalep.Format = DateTimePickerFormat.Short;
        dtTalep.Location = new Point(0, 20);
        dtTalep.Name = "dtTalep";
        dtTalep.Size = new Size(190, 28);

        lblGecerlilikEtiket.AutoSize = false;
        lblGecerlilikEtiket.Font = new Font("Segoe UI", 8.75F);
        lblGecerlilikEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblGecerlilikEtiket.Location = new Point(220, 0);
        lblGecerlilikEtiket.Name = "lblGecerlilikEtiket";
        lblGecerlilikEtiket.Size = new Size(190, 18);
        lblGecerlilikEtiket.Text = "Geçerlilik Bitişi";

        dtGecerlilik.Format = DateTimePickerFormat.Short;
        dtGecerlilik.Location = new Point(220, 20);
        dtGecerlilik.Name = "dtGecerlilik";
        dtGecerlilik.Size = new Size(190, 28);

        lblTahminiEtiket.AutoSize = false;
        lblTahminiEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTahminiEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTahminiEtiket.Margin = new Padding(0, 0, 0, 2);
        lblTahminiEtiket.Name = "lblTahminiEtiket";
        lblTahminiEtiket.Size = new Size(410, 18);
        lblTahminiEtiket.Text = "Tahmini Tutar (₺)";

        numTahmini.BorderStyle = BorderStyle.FixedSingle;
        numTahmini.DecimalPlaces = 2;
        numTahmini.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        numTahmini.Margin = new Padding(0, 0, 0, 8);
        numTahmini.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numTahmini.Name = "numTahmini";
        numTahmini.Size = new Size(410, 28);
        numTahmini.ThousandsSeparator = true;

        pnlKarar.BackColor = Color.White;
        pnlKarar.Controls.Add(cmbDurum);
        pnlKarar.Controls.Add(lblDurumEtiket);
        pnlKarar.Controls.Add(numOnaylanan);
        pnlKarar.Controls.Add(lblOnaylananEtiket);
        pnlKarar.Margin = new Padding(0, 0, 0, 8);
        pnlKarar.Name = "pnlKarar";
        pnlKarar.Size = new Size(410, 48);

        lblDurumEtiket.AutoSize = false;
        lblDurumEtiket.Font = new Font("Segoe UI", 8.75F);
        lblDurumEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblDurumEtiket.Location = new Point(0, 0);
        lblDurumEtiket.Name = "lblDurumEtiket";
        lblDurumEtiket.Size = new Size(190, 18);
        lblDurumEtiket.Text = "Durum";

        cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDurum.Items.AddRange(new object[] { "Beklemede", "Onaylandı", "Reddedildi" });
        cmbDurum.Location = new Point(0, 20);
        cmbDurum.Name = "cmbDurum";
        cmbDurum.Size = new Size(190, 28);

        lblOnaylananEtiket.AutoSize = false;
        lblOnaylananEtiket.Font = new Font("Segoe UI", 8.75F);
        lblOnaylananEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblOnaylananEtiket.Location = new Point(220, 0);
        lblOnaylananEtiket.Name = "lblOnaylananEtiket";
        lblOnaylananEtiket.Size = new Size(190, 18);
        lblOnaylananEtiket.Text = "Onaylanan Tutar (₺)";

        numOnaylanan.BorderStyle = BorderStyle.FixedSingle;
        numOnaylanan.DecimalPlaces = 2;
        numOnaylanan.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        numOnaylanan.Location = new Point(220, 20);
        numOnaylanan.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numOnaylanan.Name = "numOnaylanan";
        numOnaylanan.Size = new Size(190, 28);
        numOnaylanan.ThousandsSeparator = true;

        lblAciklamaEtiket.AutoSize = false;
        lblAciklamaEtiket.Font = new Font("Segoe UI", 8.75F);
        lblAciklamaEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblAciklamaEtiket.Margin = new Padding(0, 0, 0, 2);
        lblAciklamaEtiket.Name = "lblAciklamaEtiket";
        lblAciklamaEtiket.Size = new Size(410, 18);
        lblAciklamaEtiket.Text = "Açıklama";

        txtAciklama.BorderStyle = BorderStyle.FixedSingle;
        txtAciklama.Margin = new Padding(0, 0, 0, 8);
        txtAciklama.MaxLength = 500;
        txtAciklama.Multiline = true;
        txtAciklama.Name = "txtAciklama";
        txtAciklama.ScrollBars = ScrollBars.Vertical;
        txtAciklama.Size = new Size(410, 60);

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
        ClientSize = new Size(480, 690);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ProvizyonFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Provizyon";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        pnlTarihler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numTahmini).EndInit();
        pnlKarar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numOnaylanan).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
