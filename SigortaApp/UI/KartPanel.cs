using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SigortaApp.UI;

/// <summary>Yuvarlatılmış köşeli, ince çerçeveli kart paneli.</summary>
public class KartPanel : Panel
{
    private int _yaricap = 10;
    private Color _arkaRenk = Tema.Kart;
    private Color _kenarRenk = Tema.Cizgi;

    [Category("Görünüm")]
    [DefaultValue(10)]
    public int Yaricap
    {
        get => _yaricap;
        set { _yaricap = Math.Max(0, value); Invalidate(); }
    }

    [Category("Görünüm")]
    [DefaultValue(typeof(Color), "255, 255, 255")]
    public Color ArkaRenk
    {
        get => _arkaRenk;
        set
        {
            _arkaRenk = value;
            if (value.A == 255 && BackColor != value) base.BackColor = value;
            Invalidate();
        }
    }

    [Category("Görünüm")]
    [DefaultValue(typeof(Color), "226, 232, 240")]
    public Color KenarRenk
    {
        get => _kenarRenk;
        set { _kenarRenk = value; Invalidate(); }
    }

    protected virtual Color EtkinKenarRenk => _kenarRenk;

    public KartPanel()
    {
        DoubleBuffered = true;
        BackColor = Tema.Kart;
        Padding = new Padding(8, 6, 8, 6);
        SetStyle(ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint, true);
    }

    protected override void OnBackColorChanged(EventArgs e)
    {
        base.OnBackColorChanged(e);
        if (BackColor.A == 255) _arkaRenk = BackColor;
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(Tema.ZeminRengi(Parent));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        if (r.Width > 0 && r.Height > 0)
        {
            using var yol = Tema.YuvarlakYol(r, _yaricap);
            using var firca = new SolidBrush(_arkaRenk);
            g.FillPath(firca, yol);

            var kenar = EtkinKenarRenk;
            if (kenar.A > 0)
            {
                using var kalem = new Pen(kenar);
                g.DrawPath(kalem, yol);
            }
        }

        base.OnPaint(e);
    }
}
