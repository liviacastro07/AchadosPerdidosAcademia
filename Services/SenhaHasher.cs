using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;

namespace AchadosPerdidos.Services;

// Hash de senha com Argon2id. Formato salvo: salt:hash (ambos em Base64).
public static class SenhaHasher
{
    private static byte[] Calcular(string senha, byte[] salt)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(senha))
        {
            Salt = salt,
            MemorySize = 65536,
            Iterations = 3,
            DegreeOfParallelism = 2
        };
        return argon2.GetBytes(32);
    }

    public static string Hash(string senha)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(Calcular(senha, salt));
    }

    public static bool Verificar(string senha, string armazenado)
    {
        var partes = armazenado.Split(':');
        if (partes.Length != 2) return false;

        var calculado = Calcular(senha, Convert.FromBase64String(partes[0]));
        return CryptographicOperations.FixedTimeEquals(calculado, Convert.FromBase64String(partes[1]));
    }
}
