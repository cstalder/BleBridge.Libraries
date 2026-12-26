using System;
using System.Security.Cryptography;

namespace BleBridge.NET.BLEGattService
{
    internal class AESCoderContainer
    {
        private AESCoderECB _coderECB;

        public AESCoderContainer(byte[] key)
        {
            _coderECB = new AESCoderECB(key);
        }

        public AESCoderECB CoderECB() => _coderECB;
    }


    public class AESCoderECB
    {
        byte[] _key;

        public AESCoderECB(byte[] key)
        {
            _key = key;
        }

        public byte[] Encrypt(byte[] data, int offset, int count)
        {
            if (data == null || _key == null)
                throw new ArgumentNullException();

            using (Aes aes = Aes.Create())
            {
                aes.Mode = CipherMode.ECB;
                aes.Padding = PaddingMode.None;
                using (ICryptoTransform encryptor = aes.CreateEncryptor(_key, null))
                {
                    return encryptor.TransformFinalBlock(data, 0, data.Length);
                }
            }
        }
    }
}
