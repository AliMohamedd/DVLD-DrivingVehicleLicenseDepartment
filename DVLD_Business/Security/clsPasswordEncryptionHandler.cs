using System;
using System.Security.Cryptography;

namespace DVLD_Business.Security
{
    public class clsPasswordEncryptionHandler
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600_000;

        public static bool HashPassword(string password, ref string hashedPassword)
        {
            if (string.IsNullOrEmpty(password))
                return false;

            byte[] salt = new byte[SaltSize];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            byte[] hash;

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(HashSize);
            }

            byte[] result = new byte[SaltSize + HashSize];

            Buffer.BlockCopy(salt, 0, result, 0, SaltSize);
            Buffer.BlockCopy(hash, 0, result, SaltSize, HashSize);

            hashedPassword = Convert.ToBase64String(result);

            return !string.IsNullOrEmpty(hashedPassword);
        }

        public static bool VerifyPassword(string password, string storedPassword)
        {
            if (password == null ||
                string.IsNullOrEmpty(storedPassword))
                return false;

            try
            {
                byte[] combined =
                    Convert.FromBase64String(storedPassword);

                if (combined.Length != SaltSize + HashSize)
                    return false;

                byte[] salt = new byte[SaltSize];
                Buffer.BlockCopy(combined, 0, salt, 0, SaltSize);

                byte[] storedHash = new byte[HashSize];
                Buffer.BlockCopy(
                    combined, SaltSize, storedHash, 0, HashSize);

                byte[] enteredHash;

                using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                    password, salt, Iterations,
                    HashAlgorithmName.SHA256))
                {
                    enteredHash = pbkdf2.GetBytes(HashSize);
                }

                int difference = 0;

                for (int i = 0; i < HashSize; i++)
                    difference |= enteredHash[i] ^ storedHash[i];

                return (difference == 0);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
