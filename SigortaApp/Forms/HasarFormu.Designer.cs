#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class HasarFormu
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
    private Label lblHasarTarihEtiket;
    private DateTimePicker dtHasar;
    private Label lblTutarEtiket;
    private NumericUpDown numTutar;
    private Label lblAciklamaEtiket;
    private TextBox txtAciklama;
    private Label lblDurumEtiket;
    private ComboBox cmbDurum;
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
        lblHasarTarihEtiket = new Label();
        dtHasar = new DateTimePicker();
        lblTutarEtiket = new Label();
        numTutar = new NumericUpDown();
        lblAciklamaEtiket = new Label();
        txtAciklama = new TextBox();
        lblDurumEtiket = new Label();
        cmbDurum = new ComboBox();
        lblHata = new Label();
        pnlAlt = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnKaydet = new YuvarlakButon();
        btnIptal = new YuvarlakButon();
        pnlAlanlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numTutar).BeginInit();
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
        pnlAlanlar.Controls.Add(lblHasarTarihEtiket);
        pnlAlanlar.Controls.Add(dtHasar);
        pnlAlanlar.Controls.Add(lblTutarEtiket);
        pnlAlanlar.Controls.Add(numTutar);
        pnlAlanlar.Controls.Add(lblAciklamaEtiket);
        pnlAlanlar.Controls.Add(txtAciklama);
        pnlAlanlar.Controls.Add(lblDurumEtiket);
        pnlAlanlar.Controls.Add(cmbDurum);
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

        lblHasarTarihEtiket.AutoSize = false;
        lblHasarTarihEtiket.Font = new Font("Segoe UI", 8.75F);
        lblHasarTarihEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblHasarTarihEtiket.Margin = new Padding(0, 0, 0, 2);
        lblHasarTarihEtiket.Name = "lblHasarTarihEtiket";
        lblHasarTarihEtiket.Size = new Size(410, 18);
        lblHasarTarihEtiket.Text = "Hasar Tarihi";

        dtHasar.Format = DateTimePickerFormat.Short;
        dtHasar.Margin = new Padding(0, 0, 0, 8);
        dtHasar.MaxDate = new DateTime(2026, 12, 23, 0, 0, 0, 0);
        dtHasar.Name = "dtHasar";
        dtHasar.Size = new Size(410, 28);
        dtHasar.Value = new DateTime(2026, 12, 23, 0, 0, 0, 0);

        lblTutarEtiket.AutoSize = false;
        lblTutarEtiket.Font = new Font("Segoe UI", 8.75F);
        lblTutarEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblTutarEtiket.Margin = new Padding(0, 0, 0, 2);
        lblTutarEtiket.Name = "lblTutarEtiket";
        lblTutarEtiket.Size = new Size(410, 18);
        lblTutarEtiket.Text = "Tutar (₺)";

        numTutar.BorderStyle = BorderStyle.FixedSingle;
        numTutar.DecimalPlaces = 2;
        numTutar.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        numTutar.Margin = new Padding(0, 0, 0, 8);
        numTutar.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numTutar.Name = "numTutar";
        numTutar.Size = new Size(410, 28);
        numTutar.ThousandsSeparator = true;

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
        txtAciklama.Size = new Size(410, 80);

        lblDurumEtiket.AutoSize = false;
        lblDurumEtiket.Font = new Font("Segoe UI", 8.75F);
        lblDurumEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblDurumEtiket.Margin = new Padding(0, 0, 0, 2);
        lblDurumEtiket.Name = "lblDurumEtiket";
        lblDurumEtiket.Size = new Size(410, 18);
        lblDurumEtiket.Text = "Durum";

        cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDurum.Items.AddRange(new object[] { "Beklemede", "Onaylandı", "Reddedildi", "Ödendi" });
        cmbDurum.Margin = new Padding(0, 0, 0, 8);
        cmbDurum.Name = "cmbDurum";
        cmbDurum.Size = new Size(410, 28);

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
        ClientSize = new Size(480, 650);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "HasarFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Hasar";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numTutar).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
