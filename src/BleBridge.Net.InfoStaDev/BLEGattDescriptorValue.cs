using System.Runtime.InteropServices;
using BleApi.NET;

namespace BleBridge.Net.InfoStaDev
{
    public class BLEGattDescriptorValue
    {
        #region Internal Fields

        internal BTH_LE_GATT_DESCRIPTOR_VALUE? _value = null;

        #endregion

        #region Public Constructors

        public BLEGattDescriptorValue()
        {
        }

        #endregion

        #region Internal Constructors

        internal BLEGattDescriptorValue(BTH_LE_GATT_DESCRIPTOR_VALUE descriptorValue)
        {
            _value = descriptorValue;

            DescriptorType = descriptorValue.DescriptorType;
            DescriptorUuid = BTH_LE_UUID.Create(descriptorValue.DescriptorUuid);
            switch (DescriptorType)
            {
                case BTH_LE_GATT_DESCRIPTOR_TYPE.CharacteristicExtendedProperties:
                {
                    CharacteristicExtendedProperties_IsReliableWriteEnabled = descriptorValue.Format == 1;
                    CharacteristicExtendedProperties_IsAuxiliariesWritable = descriptorValue.Exponent == 1;
                    break;
                }
                case BTH_LE_GATT_DESCRIPTOR_TYPE.CharacteristicUserDescription:
                {
                    ClientCharacteristicConfiguration_IsSubscribeToNotification = descriptorValue.Format == 1;
                    ClientCharacteristicConfiguration_IsSubscribeToIndication = descriptorValue.Exponent == 1;
                    break;
                }
                case BTH_LE_GATT_DESCRIPTOR_TYPE.ClientCharacteristicConfiguration:
                {
                    ServerCharacteristicConfiguration_IsBroadcast = descriptorValue.Format == 1;
                    break;
                }
                case BTH_LE_GATT_DESCRIPTOR_TYPE.ServerCharacteristicConfiguration:
                {
                    CharacteristicFormat_Format = descriptorValue.Format;
                    CharacteristicFormat_Exponent = descriptorValue.Exponent;
                    CharacteristicFormat_Unit = BTH_LE_UUID.Create(descriptorValue.Unit_);
                    CharacteristicFormat_Namespace = descriptorValue.NameSpace;
                    CharacteristicFormat_Description = BTH_LE_UUID.Create(descriptorValue.Description);
                    ;
                    break;
                }
            }

            //int num3 = v.data;
            byte[] buffer = new byte[256];
            this.Data = buffer;
            uint index = 0;
            int sizeOfstruct = Marshal.SizeOf(typeof(BTH_LE_GATT_DESCRIPTOR_VALUE));

            //if (0 < num3)
            //{
            //    BTH_LE_GATT_DESCRIPTOR_VALUE dv = Marshal.PtrToStructure<BTH_LE_GATT_DESCRIPTOR_VALUE>(Marshall + n * sizeOfstruct);
            //        modopt(IsImplicitlyDereferenced) _bth_le_gatt_descriptor_valuePtr3 = v + 0x4c;
            //    do
            //    {
            //        buffer[index] = _bth_le_gatt_descriptor_valuePtr3[index];
            //        index++;
            //    }
            //    while (index < v[0x48]);
            //}
        }

        #endregion

        #region Public Properties

        public bool CharacteristicExtendedProperties_IsAuxiliariesWritable { get; set; }

        public bool CharacteristicExtendedProperties_IsReliableWriteEnabled { get; set; }

        public BTH_LE_UUID CharacteristicFormat_Description { get; set; }

        public byte CharacteristicFormat_Exponent { get; set; }

        public byte CharacteristicFormat_Format { get; set; }

        public byte CharacteristicFormat_Namespace { get; set; }

        public BTH_LE_UUID CharacteristicFormat_Unit { get; set; }

        public bool ClientCharacteristicConfiguration_IsSubscribeToIndication { get; set; }

        public bool ClientCharacteristicConfiguration_IsSubscribeToNotification { get; set; }

        public byte[] Data { get; set; }

        public BTH_LE_GATT_DESCRIPTOR_TYPE DescriptorType { get; set; }

        public BTH_LE_UUID DescriptorUuid { get; set; }

        public bool ServerCharacteristicConfiguration_IsBroadcast { get; set; }

        #endregion
    }
}
