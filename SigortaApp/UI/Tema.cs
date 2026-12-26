using System.Drawing.Drawing2D;

namespace SigortaApp.UI;

/// <summary>
/// Uygulamanın tüm renk, font ve ortak çizim yardımcılarını tek yerde toplar.
/// Renkleri buradan değiştirdiğinizde tüm özel kontroller güncellenir.
/// </summary>
public static class Tema
{
    // --- Yüzeyler ---
    public static readonly Color Arkaplan = Color.FromArgb(248, 250, 252);
    public static readonly Color Kart = Color.White;
    public static readonly Color Yuzey = Color.FromArgb(248, 250, 252);
    public static readonly Color Sidebar = Color.White;
    public static readonly Color SidebarHover = Color.FromArgb(248, 250, 252);
    public static readonly Color SidebarAktif = Color.FromArgb(239, 246, 255);
    public static readonly Color SidebarMetin = Color.FromArgb(71, 85, 105);
    public static readonly Color SidebarSoluk = Color.FromArgb(148, 163, 184);

    // --- Vurgu renkleri ---
    public static readonly Color Birincil = Color.FromArgb(37, 99, 235);
    public static readonly Color BirincilHover = Color.FromArgb(29, 78, 216);
    public static readonly Color BirincilAcik = Color.FromArgb(147, 197, 253);
    public static readonly Color BirincilYumusak = Color.FromArgb(239, 246, 255);
    public static readonly Color Secim = Color.FromArgb(239, 246, 255);

    // --- Anlamlı renkler ---
    public static readonly Color Basari = Color.FromArgb(22, 163, 74);
    public static readonly Color BasariYumusak = Color.FromArgb(240, 253, 244);
    public static readonly Color Uyari = Color.FromArgb(217, 119, 6);
    public static readonly Color UyariYumusak = Color.FromArgb(255, 251, 235);
    public static readonly Color Tehlike = Color.FromArgb(220, 38, 38);
    public static readonly Color TehlikeYumusak = Color.FromArgb(254, 242, 242);

    // --- Metin ve çizgi ---
    public static readonly Color Metin = Color.FromArgb(15, 23, 42);
    public static readonly Color MetinSoluk = Color.FromArgb(100, 116, 139);
    public static readonly Color Cizgi = Color.FromArgb(226, 232, 240);
    public static readonly Color CizgiAcik = Color.FromArgb(241, 245, 249);

    // --- Fontlar ---
    public static readonly Font Normal = new("Segoe UI", 9.5f);
    public static readonly Font Kalin = new("Segoe UI Semibold", 9.5f);
    public static readonly Font Kucuk = new("Segoe UI", 8.5f);
    public static readonly Font KucukKalin = new("Segoe UI Semibold", 8f);
    public static readonly Font Baslik = new("Segoe UI Semibold", 17.5f);
    public static readonly Font AltBaslik = new("Segoe UI Semibold", 12f);
    public static readonly Font Deger = new("Segoe UI Semibold", 18.5f);
    public static readonly Font Ikon = new("Segoe MDL2 Assets", 11.5f);
    public static readonly Font IkonKucuk = new("Segoe MDL2 Assets", 10f);
    public static readonly Font IkonBuyuk = new("Segoe MDL2 Assets", 13f);

    public static Color PoliceDurumRengi(string durum) => durum switch
    {
        "Aktif" => Basari,
        "Teklif" => Birincil,
        "İptal" => Tehlike,
        "Yenilendi" => MetinSoluk,
        _ => Uyari
    };

    public static Color HasarDurumRengi(string durum) => durum switch
    {
        "Ödendi" => Basari,
        "Onaylandı" => Birincil,
        "Reddedildi" => Tehlike,
        _ => Uyari
    };

    public static Color ProvizyonDurumRengi(string durum) => durum switch
    {
        "Onaylandı" => Basari,
        "Reddedildi" => Tehlike,
        _ => Uyari
    };

    public static Color KurumDurumRengi(string durum) => durum switch
    {
        "Aktif" => Basari,
        "Süresi Doldu" => Uyari,
        _ => MetinSoluk
    };

    /// <summary>
    /// Bir kontrolün arkasındaki ilk opak (saydam olmayan) zemin rengini bulur.
    /// Saydam ebeveynlerde Graphics.Clear siyah ürettiği için çizim öncesi bu yardımcı kullanılır.
    /// </summary>
    public static Color ZeminRengi(Control? kok, Color? yedek = null)
    {
        for (var c = kok; c != null; c = c.Parent)
        {
            var renk = c.BackColor;
            if (renk.A == 255) return renk;
        }
        return yedek ?? Arkaplan;
    }

    public static GraphicsPath YuvarlakYol(Rectangle r, int yaricap)
    {
        var yol = new GraphicsPath();
        if (r.Width <= 0 || r.Height <= 0) return yol;

        int y = Math.Min(yaricap, Math.Min(r.Width, r.Height) / 2);
        int d = y * 2;
        if (d <= 0)
        {
            yol.AddRectangle(r);
            return yol;
        }

        yol.AddArc(r.X, r.Y, d, d, 180, 90);
        yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        yol.CloseFigure();
        return yol;
    }

    /// <summary>DataGridView'i uygulama temasına uygular.</summary>
    public static void GridUygula(DataGridView g)
    {
        g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Kart;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 38;
        g.ColumnHeadersDefaultCellStyle.BackColor = Kart;
        g.ColumnHeadersDefaultCellStyle.ForeColor = MetinSoluk;
        g.ColumnHeadersDefaultCellStyle.Font = KucukKalin;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Kart;
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = MetinSoluk;
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
        g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        g.DefaultCellStyle.Font = Normal;
        g.DefaultCellStyle.ForeColor = Metin;
        g.DefaultCellStyle.BackColor = Kart;
        g.DefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
        g.DefaultCellStyle.SelectionBackColor = Secim;
        g.DefaultCellStyle.SelectionForeColor = Metin;
        g.AlternatingRowsDefaultCellStyle.BackColor = Kart;
        g.RowTemplate.Height = 42;
        g.RowHeadersVisible = false;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = CizgiAcik;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.MultiSelect = false;
        g.AutoGenerateColumns = false;
        g.ShowCellToolTips = true;
    }

    /// <summary>Sayısal/tutar sütunlarını başlığıyla birlikte sağa hizalar.</summary>
    public static void SagaHizala(params DataGridViewColumn[] kolonlar)
    {
        foreach (var k in kolonlar)
        {
            k.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            k.DefaultCellStyle.Padding = new Padding(0, 0, 14, 0);
            k.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            k.HeaderCell.Style.Padding = new Padding(0, 0, 14, 0);
        }
    }

    /// <summary>Basit giriş kontrollerini (TextBox/ComboBox/NumericUpDown) tutarlı görünüme getirir.</summary>
    public static void FormUygula(Control kok)
    {
        foreach (Control c in kok.Controls)
        {
            if (c is GirdiKutusu or AramaKutusu) continue;

            switch (c)
            {
                case TextBox t:
                    t.BorderStyle = BorderStyle.FixedSingle;
                    t.BackColor = t.ReadOnly || !t.Enabled ? CizgiAcik : Kart;
                    t.ForeColor = Metin;
                    if (!t.Font.Name.StartsWith("Segoe UI")) t.Font = Normal;
                    break;
                case ComboBox cmb:
                    cmb.FlatStyle = FlatStyle.Standard;
                    cmb.BackColor = Kart;
                    cmb.ForeColor = Metin;
                    if (!cmb.Font.Name.StartsWith("Segoe UI")) cmb.Font = Normal;
                    break;
                case DateTimePicker dt:
                    dt.Font = Normal;
                    break;
                case NumericUpDown n:
                    n.BorderStyle = BorderStyle.FixedSingle;
                    n.BackColor = n.Enabled ? Kart : CizgiAcik;
                    n.ForeColor = Metin;
                    n.Font = Normal;
                    break;
            }

            if (c.HasChildren) FormUygula(c);
        }
    }
}
