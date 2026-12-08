using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;

namespace BellissimiVini.Models;

/// <summary>
/// Creates and verifies Argon2id password hashes stored in the PHC-style format.
/// </summary>
internal static class PasswordHasher
{
    private const int MemorySizeKiB = 65536;
    private const int Iterations = 3;
    private const int DegreeOfParallelism = 2;
    private const int SaltSizeBytes = 16;
    private const int HashSizeBytes = 32;

    public static bool EstUnHachage(string valeur) =>
        valeur.StartsWith("$argon2id$", StringComparison.Ordinal);

    public static string Hacher(string motDePasse)
    {
        byte[] sel = RandomNumberGenerator.GetBytes(SaltSizeBytes);
        byte[] hachage = Calculer(motDePasse, sel);

        return $"$argon2id$v=19$m={MemorySizeKiB},t={Iterations},p={DegreeOfParallelism}" +
               $"${Convert.ToBase64String(sel)}${Convert.ToBase64String(hachage)}";
    }

    public static bool Verifier(string motDePasse, string valeurStockee)
    {
        string[] parties = valeurStockee.Split('$');
        if (parties.Length != 6 || parties[1] != "argon2id" || parties[2] != "v=19" ||
            parties[3] != $"m={MemorySizeKiB},t={Iterations},p={DegreeOfParallelism}")
        {
            return false;
        }

        try
        {
            byte[] sel = Convert.FromBase64String(parties[4]);
            byte[] hachageAttendu = Convert.FromBase64String(parties[5]);
            if (sel.Length != SaltSizeBytes || hachageAttendu.Length != HashSizeBytes)
            {
                return false;
            }

            byte[] hachageCalcule = Calculer(motDePasse, sel);
            return CryptographicOperations.FixedTimeEquals(hachageCalcule, hachageAttendu);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static byte[] Calculer(string motDePasse, byte[] sel)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(motDePasse))
        {
            Salt = sel,
            MemorySize = MemorySizeKiB,
            Iterations = Iterations,
            DegreeOfParallelism = DegreeOfParallelism
        };

        return argon2.GetBytes(HashSizeBytes);
    }
}
