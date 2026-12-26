using System.Dynamic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Server.Utils
{
    class Crypto
    {
        public const int SaltSize = 24;
        public const int HashSize = 24;
        public const int Iterations = 50;
        public static byte[] GenerateSalt()
        {
            var rng = RandomNumberGenerator.Create();
            byte[] salt = new byte[SaltSize];
            rng.GetBytes(salt);

            return salt;
        }

        public static string HashPassword(string password, byte[] salt)
        {
            // [debug] 'Rfc2898DeriveBytes.Rfc2898DeriveBytes(string, byte[], int, HashAlgorithmName)' is obsolete:
            //         'The constructors on Rfc2898DeriveBytes are obsolete. Use the static Pbkdf2 method instead.'
            // Starting in .NET 8(diagnostic SYSLIB0060), the Rfc2898DeriveBytes constructors were marked obsolete in favor of the one-shot static Rfc2898DeriveBytes.Pbkdf2 method.
            // Why this changed
            //  • Performance: The static method avoids unnecessary heap allocations for the Rfc2898DeriveBytes instance and internal buffers.
            //  • Safety: Calling.GetBytes() multiple times on an instance is a common cryptographic pitfall(subsequent calls continue the stream rather than generating independent keys).
            //  A one-shot static method prevents accidental misuse.

            // Key Differences to Watch For
            //  • Output length is a parameter:
            //    Instead of calling.GetBytes(outputLength) afterward,
            //    pass the desired byte length directly as the final argument(outputLength).
            //  • No using block needed:
            //    Because Pbkdf2 is static and returns a byte[] (or fills a Span< byte > via its overload), there is nothing to dispose.
            //  • Available overloads:
            //    Rfc2898DeriveBytes.Pbkdf2 accepts string, byte[], or ReadOnlySpan<char> / ReadOnlySpan<byte> for the password,
            //    and can also write directly to a Span<byte> destination buffer for zero - allocation scenarios.
            
            //Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA1);

            //using System.Security.Cryptography;

            salt = RandomNumberGenerator.GetBytes(16);
            int iterations = 100_000;
            int keyLength = HashSize;

            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                keyLength);
            //return Encoding.UTF8.GetString(pbkdf2.GetBytes(HashSize));
            return Encoding.UTF8.GetString(key);
        }
    }
}
