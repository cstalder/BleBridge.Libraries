using System;
using System.Runtime.InteropServices;

namespace BleApi.NET
{
    /// <summary>
    /// A class used to activate / deactivate and reset USB devices connected to the computer
    /// Exemple of use :
    /// setupapi.ActivateDevice("SpringCard Prox'N'Roll");
    /// setupapi.DeactivateDevice("SpringCard Prox'N'Roll");
    /// setupapi.ResetDevice("SpringCard Prox'N'Roll");
    /// </summary>
    public static class SetupApiConstants
    {
        #region Public Fields

        // Device properties, these properties are stored in bluetooth device objects for both BR/EDR and LE devices.
        //  {2BD67D8B-8BEB-48D5-87E0-6CDA3428040A}
        public static DevicePropertyKey DEVPKEY_Bluetooth_DeviceAddress; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Bluetooth_DeviceFlags; // DEVPROP_TYPE_UINT32
        public static DevicePropertyKey DEVPKEY_Bluetooth_DeviceManufacturer; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Bluetooth_DeviceModelNumber; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Bluetooth_DevicePID; // DEVPROP_TYPE_UINT16
        public static DevicePropertyKey DEVPKEY_Bluetooth_DeviceProductVersion; // DEVPROP_TYPE_UINT16
        public static DevicePropertyKey DEVPKEY_Bluetooth_DeviceVID; // DEVPROP_TYPE_UINT16
        public static DevicePropertyKey DEVPKEY_Bluetooth_DeviceVIDSource; // DEVPROP_TYPE_BYTE
        public static DevicePropertyKey DEVPKEY_Bluetooth_ServiceGUID; // DEVPROP_TYPE_GUID
        public static DevicePropertyKey DEVPKEY_Device_Address; // DEVPROP_TYPE_UINT32
        public static DevicePropertyKey DEVPKEY_Device_BaseContainerId; // DEVPROP_TYPE_GUID
        public static DevicePropertyKey DEVPKEY_Device_BusNumber; // DEVPROP_TYPE_UINT32
        public static DevicePropertyKey DEVPKEY_Device_BusTypeGuid; // DEVPROP_TYPE_GUID
        public static DevicePropertyKey DEVPKEY_Device_Capabilities; // DEVPROP_TYPE_UINT32
        public static DevicePropertyKey DEVPKEY_Device_Characteristics; // DEVPROP_TYPE_UINT32
        public static DevicePropertyKey DEVPKEY_Device_Class; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Device_ClassGuid; // DEVPROP_TYPE_GUID
        public static DevicePropertyKey DEVPKEY_Device_CompatibleIds; // DEVPROP_TYPE_STRING_LIST
        public static DevicePropertyKey DEVPKEY_Device_ConfigFlags; // DEVPROP_TYPE_UINT32

        //
        // Device properties
        // These DEVPKEYs correspond to the SetupAPI SPDRP_XXX device properties.
        //
        public static DevicePropertyKey DEVPKEY_Device_ContainerId; // DEVPROP_TYPE_GUID
        public static DevicePropertyKey DEVPKEY_Device_DeviceDesc; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Device_DevType; // DEVPROP_TYPE_UINT32
        public static DevicePropertyKey DEVPKEY_Device_Driver; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Device_EnumeratorName; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Device_Exclusive; // DEVPROP_TYPE_BOOLEAN
        public static DevicePropertyKey DEVPKEY_Device_FriendlyName; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Device_HardwareIds; // DEVPROP_TYPE_STRING_LIST
        public static DevicePropertyKey DEVPKEY_Device_InLocalMachineContainer; // DEVPROP_TYPE_BOOLEAN
        public static DevicePropertyKey DEVPKEY_Device_InstallState; // DEVPROP_TYPE_UINT32

        //
        // Device and Device Interface property
        // Common DEVPKEY used to retrieve the device instance id associated with devices and device interfaces.
        //
        public static DevicePropertyKey DEVPKEY_Device_InstanceId; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Device_LegacyBusType; // DEVPROP_TYPE_UINT32
        public static DevicePropertyKey DEVPKEY_Device_LocationInfo; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Device_LocationPaths; // DEVPROP_TYPE_STRING_LIST
        public static DevicePropertyKey DEVPKEY_Device_LowerFilters; // DEVPROP_TYPE_STRING_LIST
        public static DevicePropertyKey DEVPKEY_Device_Manufacturer; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Device_PDOName; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Device_PowerData; // DEVPROP_TYPE_BINARY
        public static DevicePropertyKey DEVPKEY_Device_RemovalPolicy; // DEVPROP_TYPE_UINT32
        public static DevicePropertyKey DEVPKEY_Device_RemovalPolicyDefault; // DEVPROP_TYPE_UINT32
        public static DevicePropertyKey DEVPKEY_Device_RemovalPolicyOverride; // DEVPROP_TYPE_UINT32
        public static DevicePropertyKey DEVPKEY_Device_Security; // DEVPROP_TYPE_SECURITY_DESCRIPTOR
        public static DevicePropertyKey DEVPKEY_Device_SecuritySDS; // DEVPROP_TYPE_SECURITY_DESCRIPTOR_STRING
        public static DevicePropertyKey DEVPKEY_Device_Service; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Device_UINumber; // DEVPROP_TYPE_UINT32
        public static DevicePropertyKey DEVPKEY_Device_UINumberDescFormat; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_Device_UpperFilters; // DEVPROP_TYPE_STRING_LIST
        public static DevicePropertyKey DEVPKEY_DeviceInterface_ClassGuid; // DEVPROP_TYPE_GUID
        public static DevicePropertyKey DEVPKEY_DeviceInterface_Enabled; // DEVPROP_TYPE_BOOLEAN

        //
        // Device interface properties
        //
        public static DevicePropertyKey DEVPKEY_DeviceInterface_FriendlyName; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_DeviceInterface_ReferenceString; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_DeviceInterface_Restricted; // DEVPROP_TYPE_BOOLEAN
        public static DevicePropertyKey DEVPKEY_DeviceInterface_SchematicName; // DEVPROP_TYPE_STRING
        public static DevicePropertyKey DEVPKEY_DeviceInterface_UnrestrictedAppCapabilities; // DEVPROP_TYPE_STRING_LIST

        // Bluetooth device interface GUID //  {00F40965-E89D-4487-9890-87C3ABB211F4}
        public static Guid GUID_BTH_DEVICE_INTERFACE;

        #endregion

        #region Static Constructor

        static SetupApiConstants()
        {
            // Bluetooth device interface GUID
            //  {00F40965-E89D-4487-9890-87C3ABB211F4}
            DEFINE_GUID(ref GUID_BTH_DEVICE_INTERFACE, 0x00F40965, 0xE89D, 0x4487, 0x98, 0x90, 0x87, 0xC3, 0xAB, 0xB2, 0x11, 0xF4);

            // Device properties, these properties are stored in bluetooth device objects for both BR/EDR and LE devices.
            //  {2BD67D8B-8BEB-48D5-87E0-6CDA3428040A}
            DEFINE_DEVPROPKEY(ref DEVPKEY_Bluetooth_DeviceAddress, 0x2bd67d8b, 0x8beb, 0x48d5, 0x87, 0xe0, 0x6c, 0xda, 0x34, 0x28, 0x04, 0x0a, 1); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Bluetooth_ServiceGUID, 0x2bd67d8b, 0x8beb, 0x48d5, 0x87, 0xe0, 0x6c, 0xda, 0x34, 0x28, 0x04, 0x0a, 2); // DEVPROP_TYPE_GUID
            DEFINE_DEVPROPKEY(ref DEVPKEY_Bluetooth_DeviceFlags, 0x2bd67d8b, 0x8beb, 0x48d5, 0x87, 0xe0, 0x6c, 0xda, 0x34, 0x28, 0x04, 0x0a, 3); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Bluetooth_DeviceManufacturer, 0x2bd67d8b, 0x8beb, 0x48d5, 0x87, 0xe0, 0x6c, 0xda, 0x34, 0x28, 0x04, 0x0a, 4); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Bluetooth_DeviceModelNumber, 0x2bd67d8b, 0x8beb, 0x48d5, 0x87, 0xe0, 0x6c, 0xda, 0x34, 0x28, 0x04, 0x0a, 5); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Bluetooth_DeviceVIDSource, 0x2bd67d8b, 0x8beb, 0x48d5, 0x87, 0xe0, 0x6c, 0xda, 0x34, 0x28, 0x04, 0x0a, 6); // DEVPROP_TYPE_BYTE
            DEFINE_DEVPROPKEY(ref DEVPKEY_Bluetooth_DeviceVID, 0x2bd67d8b, 0x8beb, 0x48d5, 0x87, 0xe0, 0x6c, 0xda, 0x34, 0x28, 0x04, 0x0a, 7); // DEVPROP_TYPE_UINT16
            DEFINE_DEVPROPKEY(ref DEVPKEY_Bluetooth_DevicePID, 0x2bd67d8b, 0x8beb, 0x48d5, 0x87, 0xe0, 0x6c, 0xda, 0x34, 0x28, 0x04, 0x0a, 8); // DEVPROP_TYPE_UINT16
            DEFINE_DEVPROPKEY(ref DEVPKEY_Bluetooth_DeviceProductVersion, 0x2bd67d8b, 0x8beb, 0x48d5, 0x87, 0xe0, 0x6c, 0xda, 0x34, 0x28, 0x04, 0x0a, 9); // DEVPROP_TYPE_UINT16

            //
            // Device properties
            // These DEVPKEYs correspond to the SetupAPI SPDRP_XXX device properties.
            //
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_DeviceDesc, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 2); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_HardwareIds, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 3); // DEVPROP_TYPE_STRING_LIST
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_CompatibleIds, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 4); // DEVPROP_TYPE_STRING_LIST
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_Service, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 6); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_Class, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 9); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_ClassGuid, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 10); // DEVPROP_TYPE_GUID
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_Driver, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 11); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_ConfigFlags, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 12); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_Manufacturer, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 13); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_FriendlyName, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 14); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_LocationInfo, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 15); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_PDOName, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 16); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_Capabilities, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 17); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_UINumber, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 18); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_UpperFilters, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 19); // DEVPROP_TYPE_STRING_LIST
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_LowerFilters, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 20); // DEVPROP_TYPE_STRING_LIST
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_BusTypeGuid, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 21); // DEVPROP_TYPE_GUID
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_LegacyBusType, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 22); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_BusNumber, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 23); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_EnumeratorName, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 24); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_Security, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 25); // DEVPROP_TYPE_SECURITY_DESCRIPTOR
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_SecuritySDS, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 26); // DEVPROP_TYPE_SECURITY_DESCRIPTOR_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_DevType, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 27); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_Exclusive, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 28); // DEVPROP_TYPE_BOOLEAN
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_Characteristics, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 29); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_Address, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 30); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_UINumberDescFormat, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 31); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_PowerData, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 32); // DEVPROP_TYPE_BINARY
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_RemovalPolicy, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 33); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_RemovalPolicyDefault, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 34); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_RemovalPolicyOverride, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 35); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_InstallState, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 36); // DEVPROP_TYPE_UINT32
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_LocationPaths, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 37); // DEVPROP_TYPE_STRING_LIST
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_BaseContainerId, 0xa45c254e, 0xdf1c, 0x4efd, 0x80, 0x20, 0x67, 0xd1, 0x46, 0xa8, 0x50, 0xe0, 38); // DEVPROP_TYPE_GUID

            //
            // Device and Device Interface property
            // Common DEVPKEY used to retrieve the device instance id associated with devices and device interfaces.
            //
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_InstanceId, 0x78c34fc8, 0x104a, 0x4aca, 0x9e, 0xa4, 0x52, 0x4d, 0x52, 0x99, 0x6e, 0x57, 256); // DEVPROP_TYPE_STRING

            //
            // Device Container Id
            //
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_ContainerId, 0x8c7ed206, 0x3f8a, 0x4827, 0xb3, 0xab, 0xae, 0x9e, 0x1f, 0xae, 0xfc, 0x6c, 2); // DEVPROP_TYPE_GUID
            DEFINE_DEVPROPKEY(ref DEVPKEY_Device_InLocalMachineContainer, 0x8c7ed206, 0x3f8a, 0x4827, 0xb3, 0xab, 0xae, 0x9e, 0x1f, 0xae, 0xfc, 0x6c, 4); // DEVPROP_TYPE_BOOLEAN

            //
            // Device interface properties
            //
            DEFINE_DEVPROPKEY(ref DEVPKEY_DeviceInterface_FriendlyName, 0x026e516e, 0xb814, 0x414b, 0x83, 0xcd, 0x85, 0x6d, 0x6f, 0xef, 0x48, 0x22, 2); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_DeviceInterface_Enabled, 0x026e516e, 0xb814, 0x414b, 0x83, 0xcd, 0x85, 0x6d, 0x6f, 0xef, 0x48, 0x22, 3); // DEVPROP_TYPE_BOOLEAN
            DEFINE_DEVPROPKEY(ref DEVPKEY_DeviceInterface_ClassGuid, 0x026e516e, 0xb814, 0x414b, 0x83, 0xcd, 0x85, 0x6d, 0x6f, 0xef, 0x48, 0x22, 4); // DEVPROP_TYPE_GUID
            DEFINE_DEVPROPKEY(ref DEVPKEY_DeviceInterface_ReferenceString, 0x026e516e, 0xb814, 0x414b, 0x83, 0xcd, 0x85, 0x6d, 0x6f, 0xef, 0x48, 0x22, 5); // DEVPROP_TYPE_STRING
            DEFINE_DEVPROPKEY(ref DEVPKEY_DeviceInterface_Restricted, 0x026e516e, 0xb814, 0x414b, 0x83, 0xcd, 0x85, 0x6d, 0x6f, 0xef, 0x48, 0x22, 6); // DEVPROP_TYPE_BOOLEAN
            DEFINE_DEVPROPKEY(ref DEVPKEY_DeviceInterface_UnrestrictedAppCapabilities, 0x026e516e, 0xb814, 0x414b, 0x83, 0xcd, 0x85, 0x6d, 0x6f, 0xef, 0x48, 0x22, 8); // DEVPROP_TYPE_STRING_LIST
            DEFINE_DEVPROPKEY(ref DEVPKEY_DeviceInterface_SchematicName, 0x026e516e, 0xb814, 0x414b, 0x83, 0xcd, 0x85, 0x6d, 0x6f, 0xef, 0x48, 0x22, 9); // DEVPROP_TYPE_STRING

        }

        #endregion

        #region Public Static Methods


        #endregion

        #region Private Static Methods

        private static void DEFINE_DEVPROPKEY(ref DevicePropertyKey propkey, uint a, int b, short c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k, uint pid)
        {
            propkey = new DevicePropertyKey();
            propkey.fmtid = new Guid((int)a, (short)b, c, d, e, f, g, h, i, j, k);
            propkey.pid = pid;
        }

        private static void DEFINE_GUID(ref Guid guid, uint a, int b, short c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k)
        {
            guid = new Guid((int)a, (short)b, c, d, e, f, g, h, i, j, k);
        }

        #endregion

    }
}
