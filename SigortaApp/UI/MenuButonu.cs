using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SigortaApp.UI;

/// <summary>İkonlu, aktif durumu vurgulanan sol menü öğesi.</summary>
public class MenuButonu : Button
{
    private bool _aktif;
    private bool _ustunde;
    private string _ikon = "";

    [Category("İçerik")]
    [DefaultValue("")]
    public string Ikon
    {
        get => _ikon;
        set { _ikon = value ?? ""; Invalidate(); }
    }

    [Category("Görünüm")]
    [DefaultValue(false)]
    public bool Aktif
    {
        get => _aktif;
        set { _aktif = value; Invalidate(); }
    }

    public MenuButonu()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        UseVisualStyleBackColor = false;
        Height = 36;
        Width = 204;
        Font = Tema.Normal;
        Cursor = Cursors.Hand;
        Margin = new Padding(0, 1, 0, 1);
        SetStyle(ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint, true);
    }

    protected override void OnMouseEnter(EventArgs e) { _ustunde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _ustunde = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Tema.ZeminRengi(Parent, Tema.Sidebar));

        Color zemin = _aktif ? Tema.SidebarAktif : _ustunde ? Tema.SidebarHover : Tema.Sidebar;
        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var yol = Tema.YuvarlakYol(r, 8))
        using (var firca = new SolidBrush(zemin))
            g.FillPath(firca, yol);

        if (_aktif)
        {
            using var cizgi = new SolidBrush(Tema.Birincil);
            g.FillRectangle(cizgi, 0, 8, 3, Math.Max(8, Height - 16));
        }

        var ikonRenk = _aktif ? Tema.Birincil : Tema.SidebarSoluk;
        var yaziRenk = _aktif ? Tema.Birincil : Tema.SidebarMetin;
        var yaziFont = _aktif ? Tema.Kalin : Tema.Normal;

        TextRenderer.DrawText(g, _ikon, Tema.Ikon, new Rectangle(12, 0, 26, Height), ikonRenk,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        TextRenderer.DrawText(g, Text, yaziFont, new Rectangle(42, 0, Width - 48, Height), yaziRenk,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }
}
