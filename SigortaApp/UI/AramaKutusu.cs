using System.ComponentModel;

namespace SigortaApp.UI;

/// <summary>İçinde büyüteç simgesi olan, odak vurgulu yuvarlatılmış arama kutusu.</summary>
public class AramaKutusu : KartPanel
{
    private readonly Label _lblIkon;
    private string _ipucu = "Ara...";
    private bool _odakli;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TextBox Kutu { get; }

    [Category("İçerik")]
    [DefaultValue("Ara...")]
    public string Ipucu
    {
        get => _ipucu;
        set { _ipucu = value ?? ""; Kutu.PlaceholderText = _ipucu; }
    }

    protected override Color EtkinKenarRenk => _odakli ? Tema.Birincil : KenarRenk;

    public AramaKutusu()
    {
        Height = 38;
        Width = 280;
        Yaricap = 10;
        Padding = Padding.Empty;
        Cursor = Cursors.IBeam;

        Kutu = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 9.75f),
            BackColor = Tema.Kart,
            ForeColor = Tema.Metin,
            PlaceholderText = _ipucu
        };

        _lblIkon = new Label
        {
            Name = "lblIkon",
            Text = "\uE721",
            Font = Tema.Ikon,
            ForeColor = Tema.MetinSoluk,
            AutoSize = false,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.IBeam
        };

        _lblIkon.MouseDown += (_, _) => Kutu.Focus();
        Kutu.Enter += (_, _) => { _odakli = true; _lblIkon.ForeColor = Tema.Birincil; Invalidate(); };
        Kutu.Leave += (_, _) => { _odakli = false; _lblIkon.ForeColor = Tema.MetinSoluk; Invalidate(); };

        Controls.Add(Kutu);
        Controls.Add(_lblIkon);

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

    private void Yerlestir()
    {
        _lblIkon.Bounds = new Rectangle(10, 0, 24, Height);
        Kutu.Location = new Point(38, Math.Max(0, (Height - Kutu.Height) / 2));
        Kutu.Width = Math.Max(40, Width - 38 - 12);
    }
}
