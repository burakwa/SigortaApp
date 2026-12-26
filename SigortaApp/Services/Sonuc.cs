namespace SigortaApp.Services;

public class Sonuc
{
    public bool Basarili { get; init; }
    public string Mesaj { get; init; } = "";

    public static Sonuc Ok(string mesaj = "") => new() { Basarili = true, Mesaj = mesaj };
    public static Sonuc Hata(string mesaj) => new() { Basarili = false, Mesaj = mesaj };
}

public class Sonuc<T> : Sonuc
{
    public T? Veri { get; init; }

    public static Sonuc<T> Ok(T veri, string mesaj = "") =>
        new() { Basarili = true, Mesaj = mesaj, Veri = veri };

    public static new Sonuc<T> Hata(string mesaj) =>
        new() { Basarili = false, Mesaj = mesaj };
}
