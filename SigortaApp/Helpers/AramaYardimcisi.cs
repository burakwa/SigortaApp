using System.Globalization;

namespace SigortaApp.Helpers;

/// <summary>Türkçe karakter duyarlı (İ/ı, Ş/ş, Ğ/ğ vb.) büyük/küçük harf duyarsız arama yardımcısı.</summary>
public static class AramaYardimcisi
{
    private static readonly CompareInfo Tr = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

    public static string[] KelimelereBol(string? metin) =>
        string.IsNullOrWhiteSpace(metin)
            ? Array.Empty<string>()
            : metin.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

    public static bool TumKelimelerEslesiyor(string[] kelimeler, params string?[] alanlar)
    {
        if (kelimeler.Length == 0) return true;

        foreach (var kelime in kelimeler)
        {
            bool bulundu = false;
            foreach (var alan in alanlar)
            {
                if (!string.IsNullOrEmpty(alan) && Tr.IndexOf(alan, kelime, CompareOptions.IgnoreCase) >= 0)
                {
                    bulundu = true;
                    break;
                }
            }
            if (!bulundu) return false;
        }
        return true;
    }

    public static bool AyniMetin(string? a, string? b) =>
        Tr.Compare((a ?? "").Trim(), (b ?? "").Trim(), CompareOptions.IgnoreCase) == 0;
}
