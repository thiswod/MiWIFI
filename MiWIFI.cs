using System.Security.Cryptography;
using System.Text;

namespace MiWIFI
{
    public class Encrypt
    {
        private const string Key = "a2ffa5c9be07488bbb04a3a47d3c5f6a";
        public string? Nonce { get; private set; }

        /// <summary>
        /// 初始化，生成Nonce。模拟JavaScript中的Encrypt.init()。
        /// </summary>
        /// <returns>生成的Nonce</returns>
        public string Init()
        {
            int type = 0;
            string deviceId = "b0:25:aa:94:8a:e1"; // 此设备ID在文档的JS代码中为固定值
            long time = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            int random = new Random().Next(0, 10000);

            Nonce = $"{type}_{deviceId}_{time}_{random}";
            return Nonce;
        }

        /// <summary>
        /// 生成登录所需的旧密码哈希。模拟JavaScript中的Encrypt.oldPwd(pwd)。
        /// 对应：CryptoJS.SHA1(nonce + CryptoJS.SHA1(pwd + key).toString()).toString()
        /// </summary>
        /// <param name="password">用户输入的明文密码</param>
        /// <returns>SHA1哈希的十六进制字符串（小写）</returns>
        public string OldPwd(string password)
        {
            if (string.IsNullOrEmpty(Nonce))
            {
                throw new InvalidOperationException("请先调用 Init() 方法生成 Nonce。");
            }

            // Step 1: 计算 SHA1(password + key)
            string step1Input = password + Key;
            string step1Hash = ComputeSha1Hex(step1Input);

            // Step 2: 计算 SHA1(nonce + step1Hash)
            string step2Input = Nonce + step1Hash;
            string oldPwdHash = ComputeSha1Hex(step2Input);

            return oldPwdHash;
        }

        /// <summary>
        /// 计算输入字符串的SHA1哈希值，并返回十六进制表示。
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <returns>40位小写十六进制哈希字符串</returns>
        private string ComputeSha1Hex(string input)
        {
            using (SHA1 sha1 = SHA1.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = sha1.ComputeHash(inputBytes);

                // 将字节数组转换为十六进制字符串（小写）
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // "x2" 表示两位小写十六进制
                }
                return sb.ToString();
            }
        }
    }
}