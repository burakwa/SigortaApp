using System.Security.Cryptography;

namespace SigortaApp.Helpers;

/// <summary>Parolaları PBKDF2-SHA256 ile rastgele tuz kullanarak özetler.</summary>
public static class ParolaHasher
{
    private const int TuzBoyutu = 16;
    private const int HashBoyutu = 32;
    private const int IterasyonSayisi = 100_000;

    public static (string Hash, string Salt) Olustur(string parola)
    {
        byte[] tuz = RandomNumberGenerator.GetBytes(TuzBoyutu);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(parola, tuz, IterasyonSayisi, HashAlgorithmName.SHA256, HashBoyutu);
        return (Convert.ToBase64String(hash), Convert.ToBase64String(tuz));
    }

    public static bool Dogrula(string parola, string hashBase64, string saltBase64)
    {
        try
        {
            byte[] tuz = Convert.FromBase64String(saltBase64);
            byte[] beklenen = Convert.FromBase64String(hashBase64);
            byte[] hesaplanan = Rfc2898DeriveBytes.Pbkdf2(parola, tuz, IterasyonSayisi, HashAlgorithmName.SHA256, beklenen.Length);
            return CryptographicOperations.FixedTimeEquals(hesaplanan, beklenen);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
