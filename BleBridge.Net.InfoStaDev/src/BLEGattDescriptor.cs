using System;
using System.Diagnostics;
using BleApi.NET;
using BleBridge.NET;

namespace BleBridge.Net.InfoStaDev
{
    public class BLEGattDescriptor : IBLEGattDescriptor
    {
        #region Private Fields

        private readonly IntPtr _hDevice;
        private BTH_LE_GATT_DESCRIPTOR _descriptor;

        #endregion

        #region Internal Constructors

        internal BLEGattDescriptor(IntPtr hDevice, BTH_LE_GATT_DESCRIPTOR descriptor)
        {
            _descriptor = descriptor;
            _hDevice = hDevice;
            DescriptorUuid = BTH_LE_UUID.Create(descriptor.DescriptorUuid);
        }

        #endregion

        #region Public Properties

        public ushort AttributeHandle => _descriptor.AttributeHandle;

        public ushort CharacteristicHandle => _descriptor.CharacteristicHandle;

        public BTH_LE_GATT_DESCRIPTOR_TYPE DescriptorType => _descriptor.DescriptorType;

        public BTH_LE_UUID DescriptorUuid { get; }

        public ushort ServiceHandle => _descriptor.ServiceHandle;

        #endregion

        #region Public Methods

        public BLEGattDescriptorValue Read()
            => new BLEGattDescriptorValue(BluetoothAPIs.BluetoothGATTGetDescriptorValue(_hDevice, _descriptor));

        public bool Write(BLEGattDescriptorValue value)
        {
            try
            {
                BTH_LE_GATT_DESCRIPTOR_VALUE descriptorValue = new BTH_LE_GATT_DESCRIPTOR_VALUE();
                descriptorValue.DescriptorType = value.DescriptorType;
                if (value.DescriptorType == BTH_LE_GATT_DESCRIPTOR_TYPE.ClientCharacteristicConfiguration)
                {
                    descriptorValue.Exponent = (byte)(value.ClientCharacteristicConfiguration_IsSubscribeToIndication ? 1 : 0);
                    descriptorValue.Format = (byte)(value.ClientCharacteristicConfiguration_IsSubscribeToNotification ? 1 : 0);
                }

                int num2 = BluetoothAPIs.BluetoothGATTSetDescriptorValue(_hDevice, ref _descriptor, ref descriptorValue);
                if (0 != num2)
                {
                    Trace.WriteLine($"BluetoothGATTSetDescriptorValue - Error 0x{(int)num2:X}");
                }
                else
                {
                    return true;
                }
            }
            finally
            {
            }
            //return (bool)num;

            return false;
        }

        #endregion
    }
}
