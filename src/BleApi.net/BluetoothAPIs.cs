using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace BleApi.NET
{
    public static class BluetoothAPIs
    {
        #region Public Constants

        public const uint BLUETOOTH_GATT_FLAG_FORCE_READ_FROM_DEVICE = 0x00000004;
        public const uint BLUETOOTH_GATT_FLAG_NONE = 0;

        #endregion

        #region Public Delegates

        public delegate void PfnbluetoothGattEventCallback(
            BTH_LE_GATT_EVENT_TYPE EventType,
            ref BLUETOOTH_GATT_VALUE_CHANGED_EVENT EventOutParameter,
            IntPtr Context);

        #endregion

        #region Public Enumerations

        public enum BTH_LE_GATT_EVENT_TYPE
        {
            CharacteristicValueChangedEvent
        }

        #endregion

        #region Public Static Methods

        [DllImport("BluetoothApis.dll", SetLastError = true)]
        private static extern int BluetoothGATTBeginReliableWrite(
            IntPtr hDevice, ref ulong reliableWriteContext, uint flags);

        [DllImport("BluetoothApis.dll", SetLastError = true)]
        private static extern int BluetoothGATTSetCharacteristicValue(
            IntPtr hDevice,
            ref BTH_LE_GATT_CHARACTERISTIC characteristic,
            IntPtr characteristicValue,
            ulong reliableWriteContext,
            uint flags);

        [DllImport("BluetoothApis.dll", SetLastError = true)]
        private static extern int BluetoothGATTAbortReliableWrite(
            IntPtr hDevice, ulong reliableWriteContext, uint flags);

        [DllImport("BluetoothApis.dll", SetLastError = true)]
        private static extern int BluetoothGATTEndReliableWrite(
            IntPtr hDevice, ulong reliableWriteContext, uint flags);

        [DllImport("BluetoothApis.dll", SetLastError = true)]
        public static extern uint BluetoothGATTUnregisterEvent(
            IntPtr EventHandle,
            uint Flags
        );

        //https://docs.microsoft.com/en-us/windows/win32/api/bluetoothleapis/nf-bluetoothleapis-bluetoothgattgetcharacteristics
        [DllImport("BluetoothAPIs.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int BluetoothGATTGetCharacteristics(
            IntPtr hDevice,
            ref BTH_LE_GATT_SERVICE Service,
            ushort CharacteristicsBufferCount,
            IntPtr CharacteristicsBuffer,
            out ushort CharacteristicsBufferActual,
            uint flags = BLUETOOTH_GATT_FLAG_NONE);

        public static List<BTH_LE_GATT_CHARACTERISTIC> BluetoothGATTGetCharacteristics(IntPtr handle, BTH_LE_GATT_SERVICE service, uint flags = BLUETOOTH_GATT_FLAG_NONE)
        {
            int sizeOfstruct = Marshal.SizeOf(typeof(BTH_LE_GATT_CHARACTERISTIC));
            ////////////////////////////////////////////////////////////////////////////
            // Determine Characteristic Buffer Size
            ////////////////////////////////////////////////////////////////////////////
            int hr = BluetoothGATTGetCharacteristics(handle, ref service, 0, IntPtr.Zero, out UInt16 bufferCount, flags);
            IntPtr bufferPtr = Marshal.AllocHGlobal(sizeOfstruct * bufferCount);
            ////////////////////////////////////////////////////////////////////////////
            // Retrieve Characteristics
            ////////////////////////////////////////////////////////////////////////////
            BluetoothGATTGetCharacteristics(handle, ref service, bufferCount, bufferPtr, out bufferCount, flags);
            List<BTH_LE_GATT_CHARACTERISTIC> list = new List<BTH_LE_GATT_CHARACTERISTIC>();
            for (int n = 0; n < bufferCount; n++)
            {
                list.Add(Marshal.PtrToStructure<BTH_LE_GATT_CHARACTERISTIC>(bufferPtr + n * sizeOfstruct));
            }

            Marshal.FreeHGlobal(bufferPtr);
            return list;
        }

        public static int BluetoothGATTReliableWrite(
            IntPtr hDevice,
            BTH_LE_GATT_CHARACTERISTIC characteristic,
            byte[] msg)
        {
            ulong ctx = 0;
            int hr = BluetoothGATTBeginReliableWrite(hDevice, ref ctx, 0);
            if (hr != 0)
                return hr;

            bool prepared = false;
            try
            {
                hr = BluetoothGATTWrite(hDevice, characteristic, msg, ctx);
                prepared = hr == 0;
                if (!prepared)
                    return hr;
            }
            finally
            {
                if (!prepared)
                    BluetoothGATTAbortReliableWrite(hDevice, ctx, 0);
            }

            return BluetoothGATTEndReliableWrite(hDevice, ctx, 0);
        }

        public static int BluetoothGATTWrite(
            IntPtr hDevice,
            BTH_LE_GATT_CHARACTERISTIC characteristic,
            byte[] msg,
            ulong reliableWriteContext = 0)
        {
            if (msg == null || msg.Length == 0)
                throw new ArgumentException("Message cannot be null or empty", nameof(msg));

            int totalSize = sizeof(uint) + msg.Length;
            IntPtr pValue = Marshal.AllocHGlobal(totalSize);

            try
            {
                Marshal.WriteInt32(pValue, msg.Length);
                Marshal.Copy(msg, 0, pValue + 4, msg.Length);

                int hr = BluetoothGATTSetCharacteristicValue(hDevice, ref characteristic, pValue, reliableWriteContext, 0);

                if (hr != 0)
                {
                    Trace.WriteLine($"BluetoothGATTSetCharacteristicValue - Error 0x{hr:X}");
                    if (hr == unchecked((int)0x800710D6))
                        Trace.WriteLine("Not Supported");
                }

                return hr;
            }
            finally
            {
                Marshal.FreeHGlobal(pValue);
            }
        }

        //https://docs.microsoft.com/en-us/windows/win32/api/bluetoothleapis/nf-bluetoothleapis-bluetoothgattgetcharacteristicvalue
        [DllImport("BluetoothAPIs.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int BluetoothGATTGetCharacteristicValue(
            IntPtr hDevice,
            ref BTH_LE_GATT_CHARACTERISTIC Characteristic,
            uint CharacteristicValueDataSize,
            IntPtr CharacteristicValue,
            out ushort CharacteristicValueSizeRequired,
            uint flags = BLUETOOTH_GATT_FLAG_NONE);

        public static BTH_LE_GATT_CHARACTERISTIC_VALUE BluetoothGATTGetCharacteristicValue(IntPtr handle, BTH_LE_GATT_CHARACTERISTIC characteristic, uint flags = BLUETOOTH_GATT_FLAG_NONE)
        {
            BluetoothGATTGetCharacteristicValue(handle, ref characteristic, 0, IntPtr.Zero, out ushort sizeRequired, flags);
            IntPtr characteristicValue = Marshal.AllocHGlobal(sizeRequired);

            BluetoothGATTGetCharacteristicValue(handle, ref characteristic, sizeRequired, characteristicValue, out sizeRequired, flags);
            var value = new BTH_LE_GATT_CHARACTERISTIC_VALUE(characteristicValue);
            Marshal.FreeHGlobal(characteristicValue);
            return value;
        }

        //https://docs.microsoft.com/en-us/windows/win32/api/bluetoothleapis/nf-bluetoothleapis-bluetoothgattgetcharacteristics
        [DllImport("BluetoothAPIs.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int BluetoothGATTGetDescriptors(
            IntPtr hDevice,
            ref BTH_LE_GATT_CHARACTERISTIC Characteristic,
            ushort DescriptorsBufferCount,
            IntPtr DescriptorsBuffer,
            out ushort DescriptorsBufferActual,
            uint flags = BLUETOOTH_GATT_FLAG_NONE);

        public static List<BTH_LE_GATT_DESCRIPTOR> BluetoothGATTGetDescriptors(IntPtr handle, BTH_LE_GATT_CHARACTERISTIC characteristic, uint flags = BLUETOOTH_GATT_FLAG_NONE)
        {
            int sizeOfstruct = Marshal.SizeOf(typeof(BTH_LE_GATT_DESCRIPTOR));
            ///////////////////////////////////////////////////////////////////////////
            // Determine Descriptor Buffer Size
            ////////////////////////////////////////////////////////////////////////////
            int hr = BluetoothGATTGetDescriptors(handle, ref characteristic, 0, IntPtr.Zero, out UInt16 bufferCount, flags);
            IntPtr bufferPtr = Marshal.AllocHGlobal(sizeOfstruct * bufferCount);
            ////////////////////////////////////////////////////////////////////////////
            // Retrieve Descriptors
            ////////////////////////////////////////////////////////////////////////////
            BluetoothGATTGetDescriptors(handle, ref characteristic, bufferCount, bufferPtr, out bufferCount, flags);
            List<BTH_LE_GATT_DESCRIPTOR> list = new List<BTH_LE_GATT_DESCRIPTOR>();
            for (int n = 0; n < bufferCount; n++)
            {
                list.Add(Marshal.PtrToStructure<BTH_LE_GATT_DESCRIPTOR>(bufferPtr + n * Marshal.SizeOf(typeof(BTH_LE_GATT_DESCRIPTOR))));
            }

            Marshal.FreeHGlobal(bufferPtr);
            return list;
        }

        //https://docs.microsoft.com/en-us/windows/win32/api/bluetoothleapis/nf-bluetoothleapis-bluetoothgattgetdescriptorvalue
        [DllImport("BluetoothAPIs.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int BluetoothGATTGetDescriptorValue(
            IntPtr hDevice,
            ref BTH_LE_GATT_DESCRIPTOR Descriptor,
            uint DescriptorValueDataSize,
            IntPtr DescriptorValue,
            out UInt16 DescriptorValueSizeRequired,
            uint flags = BLUETOOTH_GATT_FLAG_NONE);

        public static BTH_LE_GATT_DESCRIPTOR_VALUE BluetoothGATTGetDescriptorValue(IntPtr handle, BTH_LE_GATT_DESCRIPTOR descriptor, uint flags = BLUETOOTH_GATT_FLAG_NONE)
        {
            BluetoothGATTGetDescriptorValue(handle, ref descriptor, 0, IntPtr.Zero, out ushort sizeRequired, flags);
            IntPtr descriptorValue = Marshal.AllocHGlobal(sizeRequired);
            BluetoothGATTGetDescriptorValue(handle, ref descriptor, sizeRequired, descriptorValue, out sizeRequired, flags);
            BTH_LE_GATT_DESCRIPTOR_VALUE value = new BTH_LE_GATT_DESCRIPTOR_VALUE(descriptorValue);
            Marshal.FreeHGlobal(descriptorValue);
            return value;
        }

        // https://docs.microsoft.com/zh-cn/windows/win32/api/bluetoothleapis/nf-bluetoothleapis-bluetoothgattgetservices
        [DllImport("BluetoothAPIs.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int BluetoothGATTGetServices(IntPtr hDevice, ushort ServicesBufferCount, IntPtr ServicesBuffer, out ushort ServicesBufferActual, uint flags = BLUETOOTH_GATT_FLAG_NONE);

        public static IList<BTH_LE_GATT_SERVICE> BluetoothGATTGetServices(IntPtr hDevice, uint flags = BLUETOOTH_GATT_FLAG_NONE)
        {
            int sizeOfstruct = Marshal.SizeOf(typeof(BTH_LE_GATT_SERVICE));

            ////////////////////////////////////////////////////////////////////////////
            // Determine Services Buffer Size
            ////////////////////////////////////////////////////////////////////////////
            BluetoothGATTGetServices(hDevice, 0, IntPtr.Zero, out ushort bufferCount);
            IntPtr servicesBufferPtr = Marshal.AllocHGlobal(sizeOfstruct * bufferCount);

            ////////////////////////////////////////////////////////////////////////////
            // Retrieve Services
            ////////////////////////////////////////////////////////////////////////////
            BluetoothGATTGetServices(hDevice, bufferCount, servicesBufferPtr, out bufferCount);
            var list = new List<BTH_LE_GATT_SERVICE>();
            for (int i = 0; i < bufferCount; i++)
            {
                BTH_LE_GATT_SERVICE service = Marshal.PtrToStructure<BTH_LE_GATT_SERVICE>(servicesBufferPtr + i * Marshal.SizeOf(typeof(BTH_LE_GATT_SERVICE)));
                list.Add(service);
            }

            Marshal.FreeHGlobal(servicesBufferPtr);
            return list;
        }

        //https://docs.microsoft.com/en-us/windows/win32/api/bluetoothleapis/nf-bluetoothleapis-bluetoothgattregisterevent
        [DllImport("BluetoothAPIs.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int BluetoothGATTRegisterEvent(
            IntPtr hService,
            BTH_LE_GATT_EVENT_TYPE EventType,
            ref BLUETOOTH_GATT_VALUE_CHANGED_EVENT_REGISTRATION EventParameterIn,
            PfnbluetoothGattEventCallback callback,
            IntPtr callbackContext,
            out IntPtr pEventHandle,
            uint flags = BLUETOOTH_GATT_FLAG_NONE);

        //https://docs.microsoft.com/en-us/windows/win32/api/bluetoothleapis/nf-bluetoothleapis-bluetoothgattsetdescriptorvalue
        [DllImport("BluetoothAPIs.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int BluetoothGATTSetDescriptorValue(IntPtr hDevice, ref BTH_LE_GATT_DESCRIPTOR Descriptor, ref BTH_LE_GATT_DESCRIPTOR_VALUE value, uint flags = BLUETOOTH_GATT_FLAG_NONE);

        #endregion

        #region Nested Structures

        [StructLayout(LayoutKind.Sequential)]
        public struct BLUETOOTH_GATT_VALUE_CHANGED_EVENT
        {
            [MarshalAs(UnmanagedType.U2)]
            public ushort ChangedAttributeHandle;

            [MarshalAs(UnmanagedType.SysInt)]
            public IntPtr CharacteristicValueDataSize;

            [MarshalAs(UnmanagedType.SysInt)]
            public IntPtr CharacteristicValue;
        }

        //https://docs.microsoft.com/en-us/windows/win32/api/bthledef/ns-bthledef-bluetooth_gatt_value_changed_event_registration
        [StructLayout(LayoutKind.Sequential)]
        public struct BLUETOOTH_GATT_VALUE_CHANGED_EVENT_REGISTRATION
        {
            [MarshalAs(UnmanagedType.U2)]
            public ushort NumCharacteristics;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public BTH_LE_GATT_CHARACTERISTIC[] Characteristics;
        }

        #endregion
    }
}
