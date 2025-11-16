using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class CryptoHelper
{
    // Encrypt
    public static string Encrypt(string plainText)
    {
        byte[] iv = new byte[16];
        byte[] array;

        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(FixKey(getSecurityKey()));
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;

            using (ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
            using (MemoryStream memoryStream = new MemoryStream())
            using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
            {
                using (StreamWriter sw = new StreamWriter(cryptoStream))
                {
                    sw.Write(plainText);
                }
                array = memoryStream.ToArray();
            }
        }

        return Convert.ToBase64String(array);
    }

    // Decrypt
    public static string Decrypt(string cipherText)
    {
        byte[] iv = new byte[16];
        byte[] buffer = Convert.FromBase64String(cipherText);

        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(FixKey(getSecurityKey()));
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;

            using (ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
            using (MemoryStream memoryStream = new MemoryStream(buffer))
            using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
            using (StreamReader sr = new StreamReader(cryptoStream))
            {
                return sr.ReadToEnd();
            }
        }
    }

    // Key must be exactly 32 bytes for AES-256
    private static string FixKey(string key)
    {
        if (key.Length >= 32)
            return key.Substring(0, 32);

        return key.PadRight(32, '0');  // pad with zeros
    }

    private static  string getSecurityKey()
    {
        string SecurityKey = "RehmanDeveloperProMaxabc.1233219043@#$%";
        return SecurityKey;
    }
}
