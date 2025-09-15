using System.Security.Cryptography;
using System.Text;

namespace OpenFinance_AuthTokenPersistenceApi
{
    public static class EncryptDecrypt
    {
        public static string Encrypt(string toEncrypt)
        {
            try
            {
                var key = "RyCt4d6Wl85N4u2T";

                byte[] keyArray;
                byte[] toEncryptArray = Encoding.UTF8.GetBytes(toEncrypt);

                using (SHA256 sha256 = SHA256.Create())
                {
                    keyArray = sha256.ComputeHash(Encoding.UTF8.GetBytes(key));
                }

                using (Aes aesAlg = Aes.Create())
                {
                    aesAlg.Key = keyArray;

                    aesAlg.Mode = CipherMode.ECB;
                    aesAlg.Padding = PaddingMode.PKCS7;

                    ICryptoTransform cTransform = aesAlg.CreateEncryptor();
                    byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

                    return Convert.ToBase64String(resultArray, 0, resultArray.Length);
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static string Decrypt(string toDecrypt)
        {
            try
            {
                var key = "RyCt4d6Wl85N4u2T";

                byte[] keyArray;
                byte[] toEncryptArray = Convert.FromBase64String(toDecrypt);

                using (SHA256 sha256 = SHA256.Create())
                {
                    keyArray = sha256.ComputeHash(Encoding.UTF8.GetBytes(key));
                }

                using (Aes aesAlg = Aes.Create())
                {
                    aesAlg.Key = keyArray;

                    aesAlg.Mode = CipherMode.ECB;
                    aesAlg.Padding = PaddingMode.PKCS7;

                    ICryptoTransform cTransform = aesAlg.CreateDecryptor();
                    byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

                    return Encoding.UTF8.GetString(resultArray);
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
