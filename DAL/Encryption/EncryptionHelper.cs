using System.Security.Cryptography;
using System.Text;

/// <summary>
/// A utility class for performing AES encryption and decryption.
/// NOTE: The secret key MUST be securely stored (e.g., Azure Key Vault, HashiCorp Vault) 
/// and NEVER hardcoded in production code. The key must be 32 bytes (256 bits) long.
/// </summary>
public static class EncryptionHelper
{
    private static readonly byte[] Key = Convert.FromBase64String("m69kO7d4kXb2Pj4yE7l9aR1gL8rK/c0e9/jF5/zG7M0="); // 32 bytes for AES-256

    public static string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
        {
            return string.Empty;
        }

        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = Key;
            // Generate a unique IV for this operation
            aesAlg.GenerateIV();
            byte[] iv = aesAlg.IV;

            // Create a decryptor to perform the stream transform.
            ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, iv);

            using (MemoryStream msEncrypt = new MemoryStream())
            {
                // Write IV to the stream first so we can retrieve it later for decryption
                msEncrypt.Write(iv, 0, iv.Length);

                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                {
                    // Write all data to the stream.
                    swEncrypt.Write(plainText);
                }

                // Return the complete payload (IV + Ciphertext) as a Base64 string
                return Convert.ToBase64String(msEncrypt.ToArray());
            }
        }
    }

    /// <summary>
    /// Decrypts a Base64 string (IV + Ciphertext) back to plain text.
    /// </summary>
    /// <param name="cipherTextWithIV">The Base64 string containing the IV and encrypted data.</param>
    /// <returns>The decrypted plain text.</returns>
    public static string Decrypt(string cipherTextWithIV)
    {
        if (string.IsNullOrEmpty(cipherTextWithIV))
        {
            return string.Empty;
        }

        byte[] fullCipher = Convert.FromBase64String(cipherTextWithIV);
        string plainText = string.Empty;

        // Determine IV size (always 16 bytes for AES-256)
        const int IvSize = 16;

        if (fullCipher.Length < IvSize)
        {
            // Invalid data format
            return string.Empty;
        }

        // Extract IV and Ciphertext
        byte[] iv = new byte[IvSize];
        Array.Copy(fullCipher, 0, iv, 0, IvSize);
        byte[] cipherText = new byte[fullCipher.Length - IvSize];
        Array.Copy(fullCipher, IvSize, cipherText, 0, cipherText.Length);

        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = Key;
            aesAlg.IV = iv;

            // Create a decryptor to perform the stream transform.
            ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

            using (MemoryStream msDecrypt = new MemoryStream(cipherText))
            using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
            using (StreamReader srDecrypt = new StreamReader(csDecrypt))
            {
                // Read the decrypted bytes from the stream and place them in a string.
                plainText = srDecrypt.ReadToEnd();
            }
        }

        return plainText;
    }
}
