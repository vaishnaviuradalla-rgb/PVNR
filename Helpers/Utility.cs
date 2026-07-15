using System.Security.Cryptography;
using System.Text;

namespace PVNR_VETERINARY.Helpers
{
    public static class Utility
    {

        public const string KEY = "1$F%C&4^5@xXp4p#783sd&%^5ngj!s";

        public const int KEY_SIZE = 32;

        public const int BLOCK_SIZE = 16;

        private static byte[] m_Key = new byte[32];

        private static byte[] m_IV = new byte[16];
        private static string EncryptData(string data)
        {
            string text = null!;
            try
            {
                if (!InitKey())
                {
                    throw new ApplicationException("Error. Fail to generate key for encryption");
                }

                RijndaelManaged rijndaelManaged = new RijndaelManaged()!;
                ICryptoTransform transform = rijndaelManaged.CreateEncryptor(m_Key, m_IV);
                byte[] bytes = Encoding.ASCII.GetBytes(data);
                MemoryStream memoryStream = new MemoryStream();
                CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
                cryptoStream.Write(bytes, 0, bytes.Length);
                cryptoStream.FlushFinalBlock();
                text = Convert.ToBase64String(memoryStream.ToArray());
                cryptoStream.Close();
                memoryStream.Close();
            }
            catch (Exception)
            {
                throw new ApplicationException("Server temporarily down.Try later.");
            }

            return text;
        }

        private static string DecryptData(string data)
        {
            string result;
            try
            {
                if (!InitKey())
                {
                    throw new ApplicationException("Error. Fail to generate key for decryption");
                }

                RijndaelManaged rijndaelManaged = new RijndaelManaged()!;
                ICryptoTransform transform = rijndaelManaged.CreateDecryptor(m_Key, m_IV);
                byte[] buffer = Convert.FromBase64String(data);
                MemoryStream memoryStream = new MemoryStream(buffer);
                CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Read);
                result = new StreamReader(cryptoStream).ReadToEnd();
                cryptoStream.Close();
                memoryStream.Close();
            }
            catch (Exception)
            {
                throw new ApplicationException("Server temporarily down.Try later.");
            }

            return result;
        }

        private static bool InitKey()
        {
            try
            {
                byte[] bytes = Encoding.ASCII.GetBytes("1$F%C&4^5@xXp4p#783sd&%^5ngj!s");
                SHA256Managed sHA256Managed = new SHA256Managed();
                byte[] buffer = sHA256Managed.ComputeHash(bytes);
                buffer = sHA256Managed.ComputeHash(buffer);
                Array.Copy(buffer, 0, m_Key, 0, 32);
                Array.Copy(m_Key, 0, m_IV, 0, 16);
                Array.Sort(m_IV);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static string Encrypt(string password)
        {
            return EncryptData(password);
        }

        public static string Decrypt(string password)
        {
            return DecryptData(password);
        }   
    }
}
