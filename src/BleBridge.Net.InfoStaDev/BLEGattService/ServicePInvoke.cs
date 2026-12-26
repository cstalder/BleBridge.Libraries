using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using BleApi.Discover.net;
using BleApi.NET;
using BleBridge.NET;
using BleBridge.NET.BLEGattService;

namespace BleBridge.Net.InfoStaDev.BLEGattService;

public class ServicePInvoke : IService
{
    private readonly string _devicePath;

    #region Private Fields

    private IntPtr _hDevice;
    private BTH_LE_GATT_SERVICE? _service;
    private BTH_LE_UUID? _serviceUuid;

    #endregion

    #region Public Constructors

    public ServicePInvoke(string devicePath)
    {
        _devicePath = devicePath;
    }

    public ServicePInvoke(IntPtr hDevice, BTH_LE_GATT_SERVICE service)
    {
        _hDevice = hDevice;
        _service = service;
        _serviceUuid = BTH_LE_UUID.Create(service.ServiceUuid);
    }

    #endregion

    #region Public Properties

    public Guid CharacteristicUuid => _serviceUuid?.LongUuid ?? Guid.Empty;

    #endregion

    #region Public Methods

    public bool Connect()
    {
        if (_hDevice == IntPtr.Zero)
        {
            _hDevice = Kernel32Api.CreateFileW(
                _devicePath,
                FileAccess.Read | FileAccess.Write,
                FileShare.ReadWrite,
                IntPtr.Zero,
                FileMode.Open,
                0,
                IntPtr.Zero);
        }

        int Error = Marshal.GetLastWin32Error();
        if (Error != 0)
        {
            Console.WriteLine($"Errorcode {Error} during Call CreateFileW");
        }

        if (_hDevice == Kernel32Api.INVALID_HANDLE_VALUE)
        {
            return false;
        }

        if (_service == null)
        {
            IList<BTH_LE_GATT_SERVICE> services = BluetoothAPIs.BluetoothGATTGetServices(_hDevice);

            if (services.Count != 1)
            {
                return false;
            }

            _service = services.First();
            _serviceUuid = BTH_LE_UUID.Create(_service.Value.ServiceUuid);
        }

        return true;
    }

    public Task<IBLEGattCharacteristic> GetCharacteristicAsync(Guid serviceUuid)
    {
        throw new NotImplementedException();
    }

    public Task<List<IBLEGattCharacteristic>> GetCharacteristicsAsync()
        => Task.FromResult(GetCharacteristicsInternal());

    public List<IBLEGattCharacteristic> GetCharacteristicsInternal()
    {
        var list = BluetoothAPIs.BluetoothGATTGetCharacteristics(_hDevice, (BTH_LE_GATT_SERVICE)_service);
        List<IBLEGattCharacteristic> result = new List<IBLEGattCharacteristic>();
        foreach (var ch in list)
        {
            result.Add(new BLEGattCharacteristic(_hDevice, ch));
        }

        return result;
    }

    #endregion
}
