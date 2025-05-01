using System.Linq;
using System.Security.Cryptography;

namespace App.Models;

public static class PasswordHasher
{
    public static void CreatePasswordHash(string password, out byte[] hash, out byte[] salt)
    {
        using var hmac = new Rfc2898DeriveBytes(password, 16, 100_000, HashAlgorithmName.SHA256);
        salt = hmac.Salt;
        hash = hmac.GetBytes(32); // 256-bit hash
    }

    public static bool VerifyPassword(string password, byte[] storedHash, byte[] storedSalt)
    {
        using var hmac = new Rfc2898DeriveBytes(password, storedSalt, 100_000, HashAlgorithmName.SHA256);
        var computedHash = hmac.GetBytes(32);
        return computedHash.SequenceEqual(storedHash);
    }
}