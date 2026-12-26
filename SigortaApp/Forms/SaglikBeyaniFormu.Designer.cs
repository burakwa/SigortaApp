#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class SaglikBeyaniFormu
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel pnlAlanlar;
    private Label lblBaslik;
    private Label lblAlt;
    private Panel pnlOlcum;
    private Label lblBoyEtiket;
    private NumericUpDown numBoy;
    private Label lblKiloEtiket;
    private NumericUpDown numKilo;
    private KartPanel pnlRisk;
    private Label lblVkiDeger;
    private Label lblRiskDeger;
    private Panel pnlBayraklar;
    private CheckBox chkSigara;
    private CheckBox chkKronik;
    private CheckBox chkIlac;
    private CheckBox chkAmeliyat;
    private CheckBox chkAlerji;
    private CheckBox chkAile;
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
        pnlOlcum = new Panel();
        lblBoyEtiket = new Label();
        numBoy = new NumericUpDown();
        lblKiloEtiket = new Label();
        numKilo = new NumericUpDown();
        pnlRisk = new KartPanel();
        lblVkiDeger = new Label();
        lblRiskDeger = new Label();
        pnlBayraklar = new Panel();
        chkSigara = new CheckBox();
        chkKronik = new CheckBox();
        chkIlac = new CheckBox();
        chkAmeliyat = new CheckBox();
        chkAlerji = new CheckBox();
        chkAile = new CheckBox();
        lblAciklamaEtiket = new Label();
        txtAciklama = new TextBox();
        lblHata = new Label();
        pnlAlt = new Panel();
        pnlButonlar = new FlowLayoutPanel();
        btnKaydet = new YuvarlakButon();
        btnIptal = new YuvarlakButon();
        pnlAlanlar.SuspendLayout();
        pnlOlcum.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numBoy).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numKilo).BeginInit();
        pnlRisk.SuspendLayout();
        pnlBayraklar.SuspendLayout();
        pnlAlt.SuspendLayout();
        pnlButonlar.SuspendLayout();
        SuspendLayout();

        pnlAlanlar.AutoScroll = true;
        pnlAlanlar.BackColor = Color.White;
        pnlAlanlar.Controls.Add(lblBaslik);
        pnlAlanlar.Controls.Add(lblAlt);
        pnlAlanlar.Controls.Add(pnlOlcum);
        pnlAlanlar.Controls.Add(pnlRisk);
        pnlAlanlar.Controls.Add(pnlBayraklar);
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
        lblBaslik.Text = "Sağlık Beyanı";

        lblAlt.AutoSize = false;
        lblAlt.Font = new Font("Segoe UI", 9F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Margin = new Padding(0, 0, 0, 12);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(410, 20);

        pnlOlcum.BackColor = Color.White;
        pnlOlcum.Controls.Add(numKilo);
        pnlOlcum.Controls.Add(lblKiloEtiket);
        pnlOlcum.Controls.Add(numBoy);
        pnlOlcum.Controls.Add(lblBoyEtiket);
        pnlOlcum.Margin = new Padding(0, 0, 0, 8);
        pnlOlcum.Name = "pnlOlcum";
        pnlOlcum.Size = new Size(410, 48);

        lblBoyEtiket.AutoSize = false;
        lblBoyEtiket.Font = new Font("Segoe UI", 8.75F);
        lblBoyEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblBoyEtiket.Location = new Point(0, 0);
        lblBoyEtiket.Name = "lblBoyEtiket";
        lblBoyEtiket.Size = new Size(190, 18);
        lblBoyEtiket.Text = "Boy (cm)";

        numBoy.BorderStyle = BorderStyle.FixedSingle;
        numBoy.Location = new Point(0, 20);
        numBoy.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
        numBoy.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
        numBoy.Name = "numBoy";
        numBoy.Size = new Size(190, 28);
        numBoy.Value = new decimal(new int[] { 170, 0, 0, 0 });

        lblKiloEtiket.AutoSize = false;
        lblKiloEtiket.Font = new Font("Segoe UI", 8.75F);
        lblKiloEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblKiloEtiket.Location = new Point(220, 0);
        lblKiloEtiket.Name = "lblKiloEtiket";
        lblKiloEtiket.Size = new Size(190, 18);
        lblKiloEtiket.Text = "Kilo (kg)";

        numKilo.BorderStyle = BorderStyle.FixedSingle;
        numKilo.DecimalPlaces = 1;
        numKilo.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        numKilo.Location = new Point(220, 20);
        numKilo.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
        numKilo.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
        numKilo.Name = "numKilo";
        numKilo.Size = new Size(190, 28);
        numKilo.Value = new decimal(new int[] { 70, 0, 0, 0 });

        pnlRisk.BackColor = Color.White;
        pnlRisk.Controls.Add(lblRiskDeger);
        pnlRisk.Controls.Add(lblVkiDeger);
        pnlRisk.Margin = new Padding(0, 0, 0, 8);
        pnlRisk.Name = "pnlRisk";
        pnlRisk.Padding = new Padding(14);
        pnlRisk.Size = new Size(410, 76);
        pnlRisk.Yaricap = 10;

        lblVkiDeger.AutoSize = false;
        lblVkiDeger.BackColor = Color.White;
        lblVkiDeger.Font = new Font("Segoe UI Semibold", 11F);
        lblVkiDeger.ForeColor = Color.FromArgb(17, 24, 39);
        lblVkiDeger.Location = new Point(16, 14);
        lblVkiDeger.Name = "lblVkiDeger";
        lblVkiDeger.Size = new Size(378, 22);
        lblVkiDeger.Text = "VKİ: 24,2 · Normal";

        lblRiskDeger.AutoSize = false;
        lblRiskDeger.BackColor = Color.White;
        lblRiskDeger.Font = new Font("Segoe UI Semibold", 10F);
        lblRiskDeger.ForeColor = Color.FromArgb(100, 116, 139);
        lblRiskDeger.Location = new Point(16, 42);
        lblRiskDeger.Name = "lblRiskDeger";
        lblRiskDeger.Size = new Size(378, 22);
        lblRiskDeger.Text = "Risk düzeyi: Orta (10/100)";

        pnlBayraklar.BackColor = Color.White;
        pnlBayraklar.Controls.Add(chkSigara);
        pnlBayraklar.Controls.Add(chkKronik);
        pnlBayraklar.Controls.Add(chkIlac);
        pnlBayraklar.Controls.Add(chkAmeliyat);
        pnlBayraklar.Controls.Add(chkAlerji);
        pnlBayraklar.Controls.Add(chkAile);
        pnlBayraklar.Margin = new Padding(0, 0, 0, 8);
        pnlBayraklar.Name = "pnlBayraklar";
        pnlBayraklar.Size = new Size(410, 72);

        chkSigara.AutoSize = false;
        chkSigara.Font = new Font("Segoe UI", 9F);
        chkSigara.ForeColor = Color.FromArgb(17, 24, 39);
        chkSigara.Location = new Point(0, 0);
        chkSigara.Name = "chkSigara";
        chkSigara.Size = new Size(190, 22);
        chkSigara.Text = "Sigara kullanıyor";
        chkSigara.UseVisualStyleBackColor = true;

        chkKronik.AutoSize = false;
        chkKronik.Font = new Font("Segoe UI", 9F);
        chkKronik.ForeColor = Color.FromArgb(17, 24, 39);
        chkKronik.Location = new Point(0, 25);
        chkKronik.Name = "chkKronik";
        chkKronik.Size = new Size(190, 22);
        chkKronik.Text = "Kronik hastalık var";
        chkKronik.UseVisualStyleBackColor = true;

        chkIlac.AutoSize = false;
        chkIlac.Font = new Font("Segoe UI", 9F);
        chkIlac.ForeColor = Color.FromArgb(17, 24, 39);
        chkIlac.Location = new Point(0, 50);
        chkIlac.Name = "chkIlac";
        chkIlac.Size = new Size(190, 22);
        chkIlac.Text = "Düzenli ilaç kullanıyor";
        chkIlac.UseVisualStyleBackColor = true;

        chkAmeliyat.AutoSize = false;
        chkAmeliyat.Font = new Font("Segoe UI", 9F);
        chkAmeliyat.ForeColor = Color.FromArgb(17, 24, 39);
        chkAmeliyat.Location = new Point(220, 0);
        chkAmeliyat.Name = "chkAmeliyat";
        chkAmeliyat.Size = new Size(190, 22);
        chkAmeliyat.Text = "Geçirilmiş ameliyat var";
        chkAmeliyat.UseVisualStyleBackColor = true;

        chkAlerji.AutoSize = false;
        chkAlerji.Font = new Font("Segoe UI", 9F);
        chkAlerji.ForeColor = Color.FromArgb(17, 24, 39);
        chkAlerji.Location = new Point(220, 25);
        chkAlerji.Name = "chkAlerji";
        chkAlerji.Size = new Size(190, 22);
        chkAlerji.Text = "Alerji var";
        chkAlerji.UseVisualStyleBackColor = true;

        chkAile.AutoSize = false;
        chkAile.Font = new Font("Segoe UI", 9F);
        chkAile.ForeColor = Color.FromArgb(17, 24, 39);
        chkAile.Location = new Point(220, 50);
        chkAile.Name = "chkAile";
        chkAile.Size = new Size(190, 22);
        chkAile.Text = "Ailede kronik hastalık var";
        chkAile.UseVisualStyleBackColor = true;

        lblAciklamaEtiket.AutoSize = false;
        lblAciklamaEtiket.Font = new Font("Segoe UI", 8.75F);
        lblAciklamaEtiket.ForeColor = Color.FromArgb(100, 116, 139);
        lblAciklamaEtiket.Margin = new Padding(0, 0, 0, 2);
        lblAciklamaEtiket.Name = "lblAciklamaEtiket";
        lblAciklamaEtiket.Size = new Size(410, 18);
        lblAciklamaEtiket.Text = "Ek Açıklama";

        txtAciklama.BorderStyle = BorderStyle.FixedSingle;
        txtAciklama.Margin = new Padding(0, 0, 0, 8);
        txtAciklama.MaxLength = 500;
        txtAciklama.Multiline = true;
        txtAciklama.Name = "txtAciklama";
        txtAciklama.ScrollBars = ScrollBars.Vertical;
        txtAciklama.Size = new Size(410, 70);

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
        ClientSize = new Size(480, 610);
        Controls.Add(pnlAlanlar);
        Controls.Add(pnlAlt);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SaglikBeyaniFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Sağlık Beyanı";
        pnlAlanlar.ResumeLayout(false);
        pnlAlanlar.PerformLayout();
        pnlOlcum.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numBoy).EndInit();
        ((System.ComponentModel.ISupportInitialize)numKilo).EndInit();
        pnlRisk.ResumeLayout(false);
        pnlBayraklar.ResumeLayout(false);
        pnlAlt.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
