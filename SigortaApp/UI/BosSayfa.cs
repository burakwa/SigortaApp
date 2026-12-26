using System.ComponentModel;

namespace SigortaApp.UI;

public class BosSayfa : UserControl
{
    private string _baslik = "";
    private string _aciklama = "";

    [Category("İçerik")]
    [DefaultValue("")]
    public string Baslik
    {
        get => _baslik;
        set { _baslik = value ?? ""; _lblBaslik.Text = _baslik; }
    }

    [Category("İçerik")]
    [DefaultValue("")]
    public string Aciklama
    {
        get => _aciklama;
        set { _aciklama = value ?? ""; _lblAciklama.Text = _aciklama; }
    }

    private readonly Label _lblBaslik = new()
    {
        Font = Tema.Baslik,
        ForeColor = Tema.Metin,
        Dock = DockStyle.Top,
        Height = 52,
        AutoSize = false
    };

    private readonly Label _lblAciklama = new()
    {
        Font = Tema.Normal,
        ForeColor = Tema.MetinSoluk,
        Dock = DockStyle.Top,
        Height = 30,
        AutoSize = false
    };

    public BosSayfa()
    {
        BackColor = Tema.Arkaplan;
        Controls.Add(_lblAciklama);
        Controls.Add(_lblBaslik);
    }

    public BosSayfa(string baslik, string aciklama) : this()
    {
        Baslik = baslik;
        Aciklama = aciklama;
    }
}
