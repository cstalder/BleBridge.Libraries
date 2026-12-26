using System;
using System.Collections.Generic;
using System.Text;

namespace BleBridge.NET.BLEGattService
{
    internal class BLEDeviceCryptor : IBLEDeviceCryptor
    {
        private Dictionary<string, AESCoderContainer> _coders = new Dictionary<string, AESCoderContainer>();

        public byte[] Encrypt(byte[] data, int offset, int length) =>
            !_coders.ContainsKey("BLEDevice") ? null : _coders["BLEDevice"].CoderECB().Encrypt(data, offset, length);

        public void SetKey(byte[] key)
        {
            if (!_coders.ContainsKey("BLEDevice"))
            {
                _coders["BLEDevice"] = new AESCoderContainer(key);
            }
        }
    }

    internal interface IBLEDeviceCryptor
    {
        byte[] Encrypt(byte[] data, int offset, int length);
        void SetKey(byte[] key);
    }
}
