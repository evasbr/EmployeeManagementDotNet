using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace EmployeeDataManagement.Utils
{
    public static class SecurityUtil
    {
        public static string AESEncrypt(string plainText, string customKey, string customIv)
        {
            if (string.IsNullOrEmpty(plainText)) return string.Empty;

            byte[] key = Encoding.UTF8.GetBytes(customKey);
            byte[] iv = Encoding.UTF8.GetBytes(customIv);

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cs))
            {
                sw.Write(plainText);
            }

            return Convert.ToBase64String(ms.ToArray());
        }

        public static string AESDecrypt(string cipherText, string customKey, string customIv)
        {
            if (string.IsNullOrEmpty(cipherText)) return string.Empty;

            try
            {
                byte[] key = Encoding.UTF8.GetBytes(customKey);
                byte[] iv = Encoding.UTF8.GetBytes(customIv);

                using var aes = Aes.Create();
                aes.Key = key;
                aes.IV = iv;

                using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using var ms = new MemoryStream(Convert.FromBase64String(cipherText));
                using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                using var sr = new StreamReader(cs);

                return sr.ReadToEnd();
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string HashSHA256(string plainText)
        {
            if (string.IsNullOrEmpty(plainText)) return string.Empty;

            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainText));
            return Convert.ToHexString(bytes);
        }
    }
}