using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SigortaApp.UI;

/// <summary>İkonlu, yuvarlatılmış köşeli ve odak durumunda vurgulanan giriş kutusu.</summary>
public class GirdiKutusu : KartPanel
{
    private string _ipucu = "";
    private string _ikon = "";
    private bool _odakli;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TextBox Kutu { get; }

    [Category("İçerik")]
    [DefaultValue("")]
    public string Ipucu
    {
        get => _ipucu;
        set { _ipucu = value ?? ""; Kutu.PlaceholderText = _ipucu; }
    }

    [Category("İçerik")]
    [DefaultValue("")]
    public string Ikon
    {
        get => _ikon;
        set { _ikon = value ?? ""; Yerlestir(); Invalidate(); }
    }

    [Category("Davranış")]
    [DefaultValue(false)]
    public bool ParolaMi
    {
        get => Kutu.UseSystemPasswordChar;
        set => Kutu.UseSystemPasswordChar = value;
    }

    [Category("Davranış")]
    [DefaultValue(32767)]
    public int MaksimumUzunluk
    {
        get => Kutu.MaxLength;
        set => Kutu.MaxLength = value;
    }

    protected override Color EtkinKenarRenk => _odakli ? Tema.Birincil : KenarRenk;

    public GirdiKutusu()
    {
        Height = 44;
        Width = 348;
        Yaricap = 10;
        Padding = Padding.Empty;
        Cursor = Cursors.IBeam;

        Kutu = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10f),
            BackColor = Tema.Kart,
            ForeColor = Tema.Metin
        };

        Controls.Add(Kutu);

        Kutu.Enter += (_, _) => { _odakli = true; Invalidate(); };
        Kutu.Leave += (_, _) => { _odakli = false; Invalidate(); };

        Resize += (_, _) => Yerlestir();
        Yerlestir();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        Kutu.Focus();
        base.OnMouseDown(e);
    }

    protected override void OnBackColorChanged(EventArgs e)
    {
        base.OnBackColorChanged(e);
        if (Kutu != null && BackColor.A == 255) Kutu.BackColor = BackColor;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (string.IsNullOrEmpty(_ikon)) return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var renk = _odakli ? Tema.Birincil : Tema.MetinSoluk;
        TextRenderer.DrawText(g, _ikon, Tema.Ikon, new Rectangle(12, 0, 26, Height), renk,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    private void Yerlestir()
    {
        int sol = string.IsNullOrEmpty(_ikon) ? 14 : 42;
        Kutu.Location = new Point(sol, Math.Max(0, (Height - Kutu.Height) / 2));
        Kutu.Width = Math.Max(40, Width - sol - 14);
    }
}
