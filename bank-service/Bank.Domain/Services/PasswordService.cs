using Bank.Domain.Constants;
using Bank.Domain.Interfaces;
using Bank.Domain.Options;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace Bank.Domain.Services
{
    public class PasswordService : IPasswordService
    {
        private const string Separator = ".";
        private readonly PasswordOptions _options;
        public PasswordService(IOptions<PasswordOptions> options)
        {
            _options = options.Value;
        }

        public string GenerateHash(string password)
        {
            using var algorithm = new Rfc2898DeriveBytes(password, _options.SaltSize, _options.Iterations);
            var key = Convert.ToBase64String(algorithm.GetBytes(_options.KeySize));
            var salt = Convert.ToBase64String(algorithm.Salt);
            return $"{_options.Iterations}.{salt}.{key}";
        }

        public bool CheckPassword(string hash, string password, bool passEncripted = false)
        {
            if (passEncripted)
            {
                password = DecryptPassWithClientKey(password);
            }

            var parts = hash.Split(Separator);

            if (parts.Length != 3)
                throw new FormatException(MessageConstant.HASH_ERROR);

            var iterations = Convert.ToInt32(parts[0]);
            var salt = Convert.FromBase64String(parts[1]);
            var key = Convert.FromBase64String(parts[2]);

            using var algorithm = new Rfc2898DeriveBytes(password, salt, iterations);
            var keyToCkeck = algorithm.GetBytes(_options.KeySize);
            return keyToCkeck.SequenceEqual(key);
        }

        public string GeneratePassFromEncryptPass(string base64Cipher)
        {
            string password = DecryptPassWithClientKey(base64Cipher);
            var passwordEncript = GenerateHash(password);
            return passwordEncript;
        }

        private string DecryptPassWithClientKey(string base64Cipher)
        {
            byte[] allBytes = Convert.FromBase64String(base64Cipher);
            byte[] iv = new byte[16];
            byte[] cipherBytes = new byte[allBytes.Length - 16];

            Array.Copy(allBytes, 0, iv, 0, 16);
            Array.Copy(allBytes, 16, cipherBytes, 0, cipherBytes.Length);

            byte[] keyBytes = Encoding.UTF8.GetBytes(_options.KeyClient.PadRight(32).Substring(0, 32));

            using var aes = Aes.Create();
            aes.Key = keyBytes;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor();
            using var ms = new MemoryStream(cipherBytes);
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var reader = new StreamReader(cs, Encoding.UTF8);

            return reader.ReadToEnd();
        }
    }
}
