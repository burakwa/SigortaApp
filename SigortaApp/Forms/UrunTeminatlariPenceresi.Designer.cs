#nullable disable
using System.Drawing;
using System.Windows.Forms;
using SigortaApp.UI;

namespace SigortaApp.Forms;

partial class UrunTeminatlariPenceresi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlBaslik;
    private Label lblBaslik;
    private Label lblAlt;
    private Panel pnlArac;
    private Label lblSayi;
    private FlowLayoutPanel pnlButonlar;
    private YuvarlakButon btnEkle;
    private YuvarlakButon btnDuzenle;
    private YuvarlakButon btnCikar;
    private KartPanel kartTeminatlar;
    private DataGridView gridTeminatlar;
    private DataGridViewTextBoxColumn colTeminat;
    private DataGridViewTextBoxColumn colLimit;
    private DataGridViewTextBoxColumn colKatilim;
    private DataGridViewTextBoxColumn colBekleme;
    private DataGridViewTextBoxColumn colIstisnalar;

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
        pnlArac = new Panel();
        lblSayi = new Label();
        pnlButonlar = new FlowLayoutPanel();
        btnEkle = new YuvarlakButon();
        btnDuzenle = new YuvarlakButon();
        btnCikar = new YuvarlakButon();
        kartTeminatlar = new KartPanel();
        gridTeminatlar = new DataGridView();
        colTeminat = new DataGridViewTextBoxColumn();
        colLimit = new DataGridViewTextBoxColumn();
        colKatilim = new DataGridViewTextBoxColumn();
        colBekleme = new DataGridViewTextBoxColumn();
        colIstisnalar = new DataGridViewTextBoxColumn();
        pnlBaslik.SuspendLayout();
        pnlArac.SuspendLayout();
        pnlButonlar.SuspendLayout();
        kartTeminatlar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridTeminatlar).BeginInit();
        SuspendLayout();

        pnlBaslik.Dock = DockStyle.Top;
        pnlBaslik.Location = new Point(28, 28);
        pnlBaslik.Name = "pnlBaslik";
        pnlBaslik.Size = new Size(944, 84);
        pnlBaslik.Controls.Add(lblAlt);
        pnlBaslik.Controls.Add(lblBaslik);

        lblAlt.AutoSize = false;
        lblAlt.Dock = DockStyle.Top;
        lblAlt.Font = new Font("Segoe UI", 9.75F);
        lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
        lblAlt.Name = "lblAlt";
        lblAlt.Size = new Size(944, 28);
        lblAlt.TextAlign = ContentAlignment.MiddleLeft;

        lblBaslik.AutoSize = false;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Font = new Font("Segoe UI Semibold", 20F);
        lblBaslik.ForeColor = Color.FromArgb(17, 24, 39);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(944, 50);
        lblBaslik.Text = "Ürün Teminatları";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

        pnlArac.Dock = DockStyle.Top;
        pnlArac.Location = new Point(28, 112);
        pnlArac.Name = "pnlArac";
        pnlArac.Size = new Size(944, 58);
        pnlArac.Controls.Add(lblSayi);
        pnlArac.Controls.Add(pnlButonlar);

        lblSayi.AutoSize = false;
        lblSayi.Dock = DockStyle.Fill;
        lblSayi.Font = new Font("Segoe UI", 9F);
        lblSayi.ForeColor = Color.FromArgb(100, 116, 139);
        lblSayi.Name = "lblSayi";
        lblSayi.Size = new Size(564, 58);
        lblSayi.TextAlign = ContentAlignment.MiddleLeft;

        pnlButonlar.Dock = DockStyle.Right;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Location = new Point(564, 0);
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 6, 0, 0);
        pnlButonlar.Size = new Size(380, 58);
        pnlButonlar.Controls.Add(btnEkle);
        pnlButonlar.Controls.Add(btnDuzenle);
        pnlButonlar.Controls.Add(btnCikar);

        btnEkle.Margin = new Padding(10, 0, 0, 0);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new Size(150, 42);
        btnEkle.Text = "+  Teminat Ekle";

        btnDuzenle.Margin = new Padding(10, 0, 0, 0);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(100, 42);
        btnDuzenle.Stil = ButonStili.Ikincil;
        btnDuzenle.Text = "Düzenle";

        btnCikar.Margin = new Padding(10, 0, 0, 0);
        btnCikar.Name = "btnCikar";
        btnCikar.Size = new Size(90, 42);
        btnCikar.Stil = ButonStili.Tehlike;
        btnCikar.Text = "Çıkar";

        kartTeminatlar.Dock = DockStyle.Fill;
        kartTeminatlar.Location = new Point(28, 170);
        kartTeminatlar.Name = "kartTeminatlar";
        kartTeminatlar.Size = new Size(944, 422);
        kartTeminatlar.Controls.Add(gridTeminatlar);

        gridTeminatlar.AllowUserToAddRows = false;
        gridTeminatlar.AllowUserToDeleteRows = false;
        gridTeminatlar.AllowUserToResizeRows = false;
        gridTeminatlar.AutoGenerateColumns = false;
        gridTeminatlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridTeminatlar.BackgroundColor = Color.White;
        gridTeminatlar.BorderStyle = BorderStyle.None;
        gridTeminatlar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridTeminatlar.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        gridTeminatlar.ColumnHeadersHeight = 42;
        gridTeminatlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        gridTeminatlar.Columns.AddRange(new DataGridViewColumn[] { colTeminat, colLimit, colKatilim, colBekleme, colIstisnalar });
        gridTeminatlar.Dock = DockStyle.Fill;
        gridTeminatlar.EnableHeadersVisualStyles = false;
        gridTeminatlar.Location = new Point(0, 0);
        gridTeminatlar.MultiSelect = false;
        gridTeminatlar.Name = "gridTeminatlar";
        gridTeminatlar.ReadOnly = true;
        gridTeminatlar.RowHeadersVisible = false;
        gridTeminatlar.RowTemplate.Height = 40;
        gridTeminatlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        colTeminat.DataPropertyName = "TeminatAdi";
        colTeminat.FillWeight = 24F;
        colTeminat.HeaderText = "TEMİNAT";
        colTeminat.Name = "colTeminat";

        colLimit.DataPropertyName = "Limit";
        colLimit.FillWeight = 16F;
        colLimit.HeaderText = "LİMİT";
        colLimit.Name = "colLimit";

        colKatilim.DataPropertyName = "KatilimPayi";
        colKatilim.FillWeight = 12F;
        colKatilim.HeaderText = "KATILIM PAYI";
        colKatilim.Name = "colKatilim";

        colBekleme.DataPropertyName = "BeklemeSuresi";
        colBekleme.FillWeight = 12F;
        colBekleme.HeaderText = "BEKLEME";
        colBekleme.Name = "colBekleme";

        colIstisnalar.DataPropertyName = "Istisnalar";
        colIstisnalar.FillWeight = 36F;
        colIstisnalar.HeaderText = "İSTİSNALAR";
        colIstisnalar.Name = "colIstisnalar";

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(245, 246, 248);
        ClientSize = new Size(1000, 620);
        Controls.Add(kartTeminatlar);
        Controls.Add(pnlArac);
        Controls.Add(pnlBaslik);
        Font = new Font("Segoe UI", 9.75F);
        KeyPreview = true;
        MinimumSize = new Size(860, 480);
        Name = "UrunTeminatlariPenceresi";
        Padding = new Padding(28);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ürün Teminatları";
        pnlBaslik.ResumeLayout(false);
        pnlArac.ResumeLayout(false);
        pnlButonlar.ResumeLayout(false);
        kartTeminatlar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridTeminatlar).EndInit();
        ResumeLayout(false);
    }
}
