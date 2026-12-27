using System;
using System.Linq;
using System.Threading.Tasks;
using BleBridge.NET;
using BleBridge.NET.BLEGattService;
using BleBridge.Net.InTheHand.BluetoothLE.BLEGattService;
using CommunityToolkit.Mvvm.ComponentModel;
using InTheHand.Bluetooth;

namespace HeartMonitor.ViewModels;

public partial class HeartMonitorViewModel : ObservableObject
{
    //private bool _connected;
    private string _name;
    private int _heartRate;

    public int HeartRate
    {
        get => _heartRate;
        set => SetProperty(ref _heartRate, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public async Task InitializeAsync()
    {
        await ConnectToHRMAsync();
    }

    private async Task ConnectToHRMAsync()
    {
        // Step 1: find the BLE device handle from its GUID
        // GUID can be constructed from "{xxx....}" string using CLSID
        // Get the handle
        HeartRateService? service = null;
        Guid bluetoothInterfaceGUID = new Guid("{0000180D-0000-1000-8000-00805F9B34FB}");


        // Scan les périphériques BLE disponibles
        var devices = await Bluetooth.ScanForDevicesAsync();

        var device = devices.FirstOrDefault(d => d.Name.Contains("KettlerHRM 27104353"));

        ////var options = new RequestDeviceOptions();
        ////options.Filters.Add(new BluetoothLEScanFilter
        ////{
        ////    Name = "KettlerHRM 27104353"
        ////});
        ////options.OptionalServices.Add(bluetoothInterfaceGUID);

        ////var device = await Bluetooth.RequestDeviceAsync(options);
        var serviceITH = await device.Gatt.GetPrimaryServiceAsync(new Guid("{0000180D-0000-1000-8000-00805F9B34FB}"));
        service = new HeartRateService(new ServiceInTheHand(serviceITH));
        
        if (service == null)
            return;
        try
        {
            await service.ConnectAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

        // Step 3: now get the list of charactersitics. note how the pServiceBuffer is required from step 2
        // Step 4: now get the list of descriptors. note how the pCharBuffer is required from step 3
        // descriptors are required as we descriptors that are notification based will have to be written
        // once IsSubcribeToNotification set to true, we set the appropriate callback function
        // need for setting descriptors for notification according to
        //http://social.msdn.microsoft.com/Forums/en-US/11d3a7ce-182b-4190-bf9d-64fefc3328d9/windows-bluetooth-le-apis-event-callbacks?forum=wdk
        foreach (var characteristic in service.Characteristics)
        {
            // set the appropriate callback function when the descriptor change value
            if (await characteristic.AddNotificationAsync())
            {
                characteristic.Notification += CharacteristicNotification;
            }
        }
    }

    private void CharacteristicNotification(IntPtr hDevice, IBLEGattCharacteristic characteristic, ushort attributeHandle, byte[] value)
        => HeartRate = value[1];
}
