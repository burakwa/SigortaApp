using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SigortaApp.UI;

public enum ButonStili { Birincil, Ikincil, Tehlike }

/// <summary>Yuvarlatılmış köşeli, üç farklı stilde minimal özel buton.</summary>
public class YuvarlakButon : Button
{
    private ButonStili _stil = ButonStili.Birincil;
    private int _koseYaricapi = 8;
    private bool _ustunde, _basili;

    [Category("Görünüm")]
    [DefaultValue(ButonStili.Birincil)]
    public ButonStili Stil
    {
        get => _stil;
        set { _stil = value; Invalidate(); }
    }

    [Category("Görünüm")]
    [DefaultValue(8)]
    public int KoseYaricapi
    {
        get => _koseYaricapi;
        set { _koseYaricapi = Math.Max(0, value); Invalidate(); }
    }

    public YuvarlakButon()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        UseVisualStyleBackColor = false;
        Cursor = Cursors.Hand;
        Font = Tema.Kalin;
        Height = 38;
        SetStyle(ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint, true);
    }

    protected override void OnMouseEnter(EventArgs e) { _ustunde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _ustunde = false; _basili = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _basili = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _basili = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e)
    {
        Cursor = Enabled ? Cursors.Hand : Cursors.Default;
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Tema.ZeminRengi(Parent));

        Color zemin, yazi;
        Color? kenar = null;

        switch (_stil)
        {
            case ButonStili.Ikincil:
                zemin = _basili ? Color.FromArgb(241, 245, 249)
                      : _ustunde ? Color.FromArgb(248, 250, 252) : Tema.Kart;
                yazi = Tema.Metin;
                kenar = Tema.Cizgi;
                break;

            case ButonStili.Tehlike:
                zemin = _basili ? Color.FromArgb(254, 202, 202)
                      : _ustunde ? Color.FromArgb(254, 226, 226) : Color.FromArgb(255, 245, 245);
                yazi = Tema.Tehlike;
                kenar = Color.FromArgb(254, 202, 202);
                break;

            default:
                zemin = _basili || _ustunde ? Tema.BirincilHover : Tema.Birincil;
                yazi = Color.White;
                break;
        }

        if (!Enabled)
        {
            zemin = Color.FromArgb(248, 250, 252);
            yazi = Color.FromArgb(148, 163, 184);
            kenar = Tema.Cizgi;
        }

        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        if (r.Width > 0 && r.Height > 0)
        {
            using var yol = Tema.YuvarlakYol(r, _koseYaricapi);
            using (var firca = new SolidBrush(zemin)) g.FillPath(firca, yol);
            if (kenar != null)
            {
                using var kalem = new Pen(kenar.Value);
                g.DrawPath(kalem, yol);
            }
        }

        TextRenderer.DrawText(g, Text, Font, ClientRectangle, yazi,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }
}
