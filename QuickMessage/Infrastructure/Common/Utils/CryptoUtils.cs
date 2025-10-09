using System;
using System.Security.Cryptography;
using System.Text;

namespace QuickMessage.Infrastructure.Common.Utils
{
    /// <summary>
    /// 加解密工具类，支持多重加密服务（Base64+Aes+Base64），用于保护系统重要数据。
    /// </summary>
    public static class CryptoUtils
    {
        // 默认密钥和IV，生产环境请安全存储和管理
        // 从系统配置读取密钥和IV
        private static string DefaultKey => Configuration.SystemSettings.CryptoKey;
        private static string DefaultIV => Configuration.SystemSettings.CryptoIV;

        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="plainText">明文</param>
        /// <param name="key">密钥（可选）</param>
        /// <param name="iv">IV向量（可选）</param>
        /// <returns>最终Base64密文</returns>
        public static string Encrypt(string plainText, string? key = null, string? iv = null)
        {
            // 1. 原始数据Base64编码
            var base64Plain = Convert.ToBase64String(Encoding.UTF8.GetBytes(plainText));

            // 2. AES加密
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes((key ?? DefaultKey).PadRight(16).Substring(0, 16));
            aes.IV = Encoding.UTF8.GetBytes((iv ?? DefaultIV).PadRight(16).Substring(0, 16));
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var encryptor = aes.CreateEncryptor();
            var plainBytes = Encoding.UTF8.GetBytes(base64Plain);
            var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            // 3. 加密后再次Base64编码
            return Convert.ToBase64String(cipherBytes);
        }

        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="cipherText">最终Base64密文</param>
        /// <param name="key">密钥（可选）</param>
        /// <param name="iv">IV向量（可选）</param>
        /// <returns>明文</returns>
        public static string Decrypt(string cipherText, string? key = null, string? iv = null)
        {
            // 1. Base64解码
            var cipherBytes = Convert.FromBase64String(cipherText);

            // 2. AES解密
            using var aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes((key ?? DefaultKey).PadRight(16).Substring(0, 16));
            aes.IV = Encoding.UTF8.GetBytes((iv ?? DefaultIV).PadRight(16).Substring(0, 16));
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor();
            var base64PlainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

            // 3. 解密后Base64解码还原明文
            var base64Plain = Encoding.UTF8.GetString(base64PlainBytes);
            var plainBytes = Convert.FromBase64String(base64Plain);
            return Encoding.UTF8.GetString(plainBytes);
        }
    }
}