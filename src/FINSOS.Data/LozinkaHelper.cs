using System.Security.Cryptography;
using System.Text;

namespace FINSOS.Data;

/// <summary>
/// Jednostavno heširanje lozinke (SHA-256 + so) - dovoljno za potrebe ovog projekta,
/// nije zamena za punu autentifikaciju (npr. ASP.NET Core Identity) u produkciji.
/// </summary>
public static class LozinkaHelper
{
    private const string So = "FINSOS-so";

    public static string Hesiraj(string lozinka)
    {
        var bajtovi = Encoding.UTF8.GetBytes(So + lozinka);
        var hash = SHA256.HashData(bajtovi);
        return Convert.ToBase64String(hash);
    }

    public static bool Proveri(string lozinka, string hash) => Hesiraj(lozinka) == hash;
}
