using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SigortaApp.UI;

/// <summary>Başlık, değer, alt not ve opsiyonel ikon içeren minimal özet kartı.</summary>
public class OzetKarti : KartPanel
{
    private string _baslik = "BAŞLIK";
    private string _deger = "–";
    private string _alt = "";
    private string _ikon = "";
    private Color _ikonArkaRenk = Tema.BirincilYumusak;
    private Color _ikonRenk = Tema.Birincil;

    [Category("İçerik")]
    [DefaultValue("BAŞLIK")]
    public string Baslik
    {
        get => _baslik;
        set { _baslik = value ?? ""; Invalidate(); }
    }

    [Category("İçerik")]
    [DefaultValue("–")]
    public string Deger
    {
        get => _deger;
        set { _deger = value ?? ""; Invalidate(); }
    }

    [Category("İçerik")]
    [DefaultValue("")]
    public string Alt
    {
        get => _alt;
        set { _alt = value ?? ""; Invalidate(); }
    }

    [Category("İçerik")]
    [DefaultValue("")]
    public string Ikon
    {
        get => _ikon;
        set { _ikon = value ?? ""; Invalidate(); }
    }

    [Category("Görünüm")]
    [DefaultValue(typeof(Color), "239, 246, 255")]
    public Color IkonArkaRenk
    {
        get => _ikonArkaRenk;
        set { _ikonArkaRenk = value; Invalidate(); }
    }

    [Category("Görünüm")]
    [DefaultValue(typeof(Color), "37, 99, 235")]
    public Color IkonRenk
    {
        get => _ikonRenk;
        set { _ikonRenk = value; Invalidate(); }
    }

    public OzetKarti()
    {
        Padding = new Padding(18, 14, 16, 12);
        BackColor = Tema.Kart;
        Yaricap = 10;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int sol = Padding.Left;
        int sag = Padding.Right;
        int ust = Padding.Top;
        int icerikGenislik = Math.Max(40, Width - sol - sag);

        const int ikonBoyut = 28;
        bool ikonVar = !string.IsNullOrWhiteSpace(_ikon);
        int baslikGenislik = ikonVar ? Math.Max(20, icerikGenislik - ikonBoyut - 8) : icerikGenislik;

        if (ikonVar)
        {
            var r = new Rectangle(Width - ikonBoyut - sag, ust - 2, ikonBoyut, ikonBoyut);
            using var yol = Tema.YuvarlakYol(r, 7);
            using var firca = new SolidBrush(_ikonArkaRenk);
            g.FillPath(firca, yol);
            TextRenderer.DrawText(g, _ikon, Tema.IkonKucuk, r, _ikonRenk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        TextRenderer.DrawText(g, _baslik, Tema.KucukKalin,
            new Rectangle(sol, ust, baslikGenislik, 22), Tema.MetinSoluk,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

        var degerAlani = new Rectangle(sol, ust + 26, icerikGenislik, 34);
        DegerCiz(g, _deger, degerAlani, icerikGenislik);

        TextRenderer.DrawText(g, _alt, Tema.Kucuk,
            new Rectangle(sol, ust + 64, icerikGenislik, 20), Tema.MetinSoluk,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
    }

    private static void DegerCiz(Graphics g, string metin, Rectangle alan, int maxGenislik)
    {
        var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
        float boyut = Tema.Deger.Size;
        if (TextRenderer.MeasureText(g, metin, Tema.Deger, Size.Empty, flags).Width <= maxGenislik)
        {
            TextRenderer.DrawText(g, metin, Tema.Deger, alan, Tema.Metin,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            return;
        }

        while (boyut > 12.5f)
        {
            boyut -= 1f;
            using var f = new Font(Tema.Deger.FontFamily, boyut, Tema.Deger.Style);
            if (TextRenderer.MeasureText(g, metin, f, Size.Empty, flags).Width <= maxGenislik || boyut <= 13f)
            {
                TextRenderer.DrawText(g, metin, f, alan, Tema.Metin,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                return;
            }
        }
    }
}
