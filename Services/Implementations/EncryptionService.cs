using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Services.Interfaces;
using System.Security.Cryptography;

namespace Services.Implementations
{
    public class EncryptionService : IEncryptionService
    {

        private readonly byte[] Key;
        public EncryptionService(IConfiguration config)
        {
            try
            {
                Key = Convert.FromBase64String(config["Encryption:Key"]);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException("Encryption Key or IV is not a valid Base64 string in configuration.");
            }

            if (Key.Length != 16 && Key.Length != 24 && Key.Length != 32)
            {
                throw new InvalidOperationException("AES Key must be 16, 24, or 32 bytes.");
            }
        }


        private const int IvSize = 16;

        // =================================================================================
        // ENCRYPTION
        // =================================================================================
        public async Task EncryptStreamAsync(Stream inputStream, Stream outputStream)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = this.Key;

                aes.GenerateIV();

                await outputStream.WriteAsync(aes.IV, 0, aes.IV.Length);

                using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                using (var cryptoStream = new CryptoStream(outputStream, encryptor, CryptoStreamMode.Write,true))
                {
                    await inputStream.CopyToAsync(cryptoStream);

                    cryptoStream.FlushFinalBlock();
                }
            }
        }

        // =================================================================================
        // DECRYPTION
        // =================================================================================
        /// <summary>
        /// Decrypts a stream that starts with a 16-byte IV followed by cipher-text.
        /// </summary>
        /// <param name="inputStream">The stream containing the IV and cipher-text.</param>
        /// <returns>A MemoryStream containing the decrypted plaintext. The caller is responsible for disposing of this stream.</returns>
        public async Task<Stream> DecryptStreamAsync(Stream inputStream)
        {
            var outputStream = new MemoryStream();

            var iv = new byte[IvSize];
            if (await inputStream.ReadAsync(iv, 0, IvSize) != IvSize)
            {
                throw new CryptographicException("Input stream is too short or corrupted: could not read IV.");
            }

            using (var aes = Aes.Create())
            {
                aes.Key = this.Key;

                aes.IV = iv;

                using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                using (var cryptoStream = new CryptoStream(inputStream, decryptor, CryptoStreamMode.Read))
                {
                    await cryptoStream.CopyToAsync(outputStream);
                }
            }

            outputStream.Seek(0, SeekOrigin.Begin);
            return outputStream;
        }
    }
}
