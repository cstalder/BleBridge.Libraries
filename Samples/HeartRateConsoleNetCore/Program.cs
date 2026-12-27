using System.Runtime.InteropServices;
using BleApi.Discover.net;
using BleApi.NET;
using BleBridge.NET;
using Vanara.PInvoke;
using static Vanara.PInvoke.SetupAPI;
using static BleApi.NET.BluetoothAPIs;

HeartRateConsoleNetCore.Program program = new HeartRateConsoleNetCore.Program();
program.ConnectToHRM();

namespace HeartRateConsoleNetCore
{
    // See https://aka.ms/new-console-template for more information

    public class Program
    {
        #region Private Static Methods

        private static void Notify(BTH_LE_GATT_EVENT_TYPE EventType, ref BLUETOOTH_GATT_VALUE_CHANGED_EVENT EventOutParameter, IntPtr Context)
        {
            BLUETOOTH_GATT_VALUE_CHANGED_EVENT ValueChangedEventParameters = EventOutParameter;
            var bth_le_gatt_characteristic_value = new BTH_LE_GATT_CHARACTERISTIC_VALUE(EventOutParameter.CharacteristicValue);

            int heart_rate = 0;

            if (0 == bth_le_gatt_characteristic_value.DataSize)
            {
                Console.WriteLine("No Data");
            }
            else
            {
                if (0x01 == (bth_le_gatt_characteristic_value.Data[0] & 0x01))
                {
                    heart_rate = bth_le_gatt_characteristic_value.Data[1] * 256 + bth_le_gatt_characteristic_value.Data[2];
                }
                else
                {
                    heart_rate = bth_le_gatt_characteristic_value.Data[1];
                }
            }

            Console.WriteLine(heart_rate);
        }

        #endregion

        #region Private Methods

        public void ConnectToHRM()
        {
            // Step 1: find the BLE device handle from its GUID
            // GUID can be constructed from "{xxx....}" string using CLSID
            // Get the handle
            Guid BluetoothInterfaceGUID = new Guid("{0000180D-0000-1000-8000-00805F9B34FB}");
            Console.WriteLine($"GetHandle for : {BluetoothInterfaceGUID}");

            IntPtr hLEDevice = GetHandle(BluetoothInterfaceGUID);

            Console.WriteLine($"GetHandle create : {hLEDevice}");

            // Step 2: Get a list of services that the device advertises
            // first send 0, NULL as the parameters to BluetoothGATTServices inorder to get the number of
            // services in serviceBufferCount
            var services = BluetoothGATTGetServices(hLEDevice);
            Console.WriteLine($"BluetoothGATTGetServices is : {AllGattServices.lookup(services.FirstOrDefault().ServiceUuid)}");
            BTH_LE_GATT_SERVICE service = services.FirstOrDefault();

            // Step 3: now get the list of charactersitics. note how the pServiceBuffer is required from step 2
            var Characteristics = BluetoothGATTGetCharacteristics(hLEDevice, service);
            // Step 4: now get the list of descriptors. note how the pCharBuffer is required from step 3
            // descriptors are required as we descriptors that are notification based will have to be written
            // once IsSubcribeToNotification set to true, we set the appropriate callback function
            // need for setting descriptors for notification according to
            //http://social.msdn.microsoft.com/Forums/en-US/11d3a7ce-182b-4190-bf9d-64fefc3328d9/windows-bluetooth-le-apis-event-callbacks?forum=wdk
            foreach (var ch in Characteristics)
            {
                var characteristic = ch;
                Console.WriteLine($"BluetoothGATTGetCharacteristics is : {AllGattCharacteristics.lookup(characteristic.CharacteristicUuid)}");

                ///////////////////////////////////////////////////////////////////////////
                // Determine Descriptor Buffer Size
                ////////////////////////////////////////////////////////////////////////////
                var descriptors = BluetoothGATTGetDescriptors(hLEDevice, characteristic);
                foreach (var d in descriptors)
                {
                    Console.WriteLine($"BluetoothGATTGetDescriptors is : {AllGattDescriptors.lookup(d.DescriptorUuid)}");

                    var descriptor = d;
                    BTH_LE_GATT_DESCRIPTOR_VALUE value = BluetoothGATTGetDescriptorValue(hLEDevice, descriptor);

                    // you may also get a descriptor that is read (and not notify) andi am guessing the attribute handle is out of limits
                    // we set all descriptors that are notifiable to notify us via IsSubstcibeToNotification
                    if (descriptor.AttributeHandle < 255)
                    {
                        BTH_LE_GATT_DESCRIPTOR_VALUE descriptorValue = new BTH_LE_GATT_DESCRIPTOR_VALUE();
                        descriptorValue.DescriptorType = BTH_LE_GATT_DESCRIPTOR_TYPE.ClientCharacteristicConfiguration;
                        descriptorValue.Format = 1;
                        descriptorValue.Exponent = 0;

                        int num2 = BluetoothGATTSetDescriptorValue(hLEDevice, ref descriptor, ref descriptorValue);
                    }
                }

                // set the appropriate callback function when the descriptor change value
                if (characteristic.IsNotifiable)
                {
                    BTH_LE_GATT_EVENT_TYPE eventType = BTH_LE_GATT_EVENT_TYPE.CharacteristicValueChangedEvent;
                    BLUETOOTH_GATT_VALUE_CHANGED_EVENT_REGISTRATION eventRegistration = new BLUETOOTH_GATT_VALUE_CHANGED_EVENT_REGISTRATION();
                    eventRegistration.Characteristics = new BTH_LE_GATT_CHARACTERISTIC[1];
                    eventRegistration.NumCharacteristics = 1;
                    eventRegistration.Characteristics[0].ServiceHandle = characteristic.ServiceHandle;
                    eventRegistration.Characteristics[0].AttributeHandle = characteristic.AttributeHandle;
                    eventRegistration.Characteristics[0].CharacteristicValueHandle = characteristic.CharacteristicValueHandle;
                    eventRegistration.Characteristics[0].CharacteristicUuid = characteristic.CharacteristicUuid;
                    eventRegistration.Characteristics[0].IsBroadcastable = characteristic.IsBroadcastable;
                    eventRegistration.Characteristics[0].IsReadable = characteristic.IsReadable;
                    eventRegistration.Characteristics[0].IsWritable = characteristic.IsWritable;
                    eventRegistration.Characteristics[0].IsWritableWithoutResponse = characteristic.IsWritableWithoutResponse;
                    eventRegistration.Characteristics[0].IsSignedWritable = characteristic.IsSignedWritable;
                    eventRegistration.Characteristics[0].IsNotifiable = characteristic.IsNotifiable;
                    eventRegistration.Characteristics[0].IsIndicatable = characteristic.IsIndicatable;
                    eventRegistration.Characteristics[0].HasExtendedProperties = characteristic.HasExtendedProperties;

                    PfnbluetoothGattEventCallback fCb = new PfnbluetoothGattEventCallback(Notify);
                    IntPtr fHdl = (IntPtr)GCHandle.Alloc(this);
                    var result = BluetoothGATTRegisterEvent(
                        hLEDevice,
                        eventType,
                        ref eventRegistration,
                        fCb,
                        fHdl,
                        out IntPtr ev);

                    Console.WriteLine($"BluetoothGATTRegisterEvent is : {result}");
                    Console.WriteLine($"BluetoothGATTRegisterEvent Handle is : {ev.ToString()}");
                }
                else if (characteristic.IsReadable)
                {
                    BluetoothGATTGetCharacteristicValue(hLEDevice, characteristic);
                }
            }

            // go into an inf loop that sleeps. you will ideally see notifications from the HR device
            while (true)
            {
                Thread.Sleep(1000);
            }
        }

        // This function works to get a handle for a BLE device based on its GUID
        private IntPtr GetHandle(Guid AGuid)
        {
            Guid BluetoothInterfaceGUID = AGuid;
            IntPtr hComm = IntPtr.Zero;

            foreach (var device in SetupApiHelper.GetAllBLEDevices(BluetoothInterfaceGUID))
            {
                try
                {
                    Console.WriteLine($"CreateFileW with {device.DevicePath}");
                    hComm = Kernel32Api.CreateFileW(
                        device.DevicePath,
                        FileAccess.ReadWrite,
                        FileShare.ReadWrite,
                        IntPtr.Zero,
                        FileMode.Open,
                        0,
                        IntPtr.Zero);
                }
                catch (Exception ex)
                {
                }
            }
            return hComm;
        }

        #endregion
    }
}
