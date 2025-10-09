using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Services.Interfaces;
using System.Security.Cryptography;

namespace Services.Implementations
{
    public class EncryptionService : IEncryptionService
    {
        private readonly byte[] Key;
        private readonly byte[] IV;

        public EncryptionService(IConfiguration config)
        {
            try
            {
                var keyString = config["Encryption:Key"];
                var ivString = config["Encryption:IV"];
            }
            catch (FormatException)
            {
                throw new InvalidOperationException("Encryption Key or IV is not a valid Base64 string in configuration.");
            }

            if (Key.Length != 16 && Key.Length != 24 && Key.Length != 32)
            {
                throw new InvalidOperationException("AES Key must be 16, 24, or 32 bytes.");
            }
            if (IV.Length != 16)
            {
                throw new InvalidOperationException("AES IV must be 16 bytes.");
            }
        }

        public async Task EncryptStreamAsync(Stream inputStream, Stream outputStream)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;

                using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                using (var cryptoStream = new CryptoStream(outputStream, encryptor, CryptoStreamMode.Write))
                {
                    await inputStream.CopyToAsync(cryptoStream);
                }
            }
        }

        public Stream DecryptStream(Stream inputStream)
        {
            var outputStream = new MemoryStream();
            using (var aes = Aes.Create())
            {
                aes.Key = this.Key;
                aes.IV = this.IV;

                using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                using (var cryptoStream = new CryptoStream(inputStream, decryptor, CryptoStreamMode.Read))
                {
                    cryptoStream.CopyTo(outputStream);
                }
            }
            outputStream.Seek(0, SeekOrigin.Begin);
            return outputStream;
        }
    }
}
