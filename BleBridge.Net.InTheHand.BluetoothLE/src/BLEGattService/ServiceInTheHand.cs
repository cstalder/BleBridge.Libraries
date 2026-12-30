using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BleBridge.NET;
using BleBridge.NET.BLEGattService;
using InTheHand.Bluetooth;

namespace BleBridge.Net.InTheHand.BluetoothLE.BLEGattService;

public class ServiceInTheHand : IService
{
    #region Private Fields

    private readonly GattService _service;
    private readonly Func<GattService, Task>? _refreshEmptyServiceAsync;

    #endregion

    #region Public Constructors

    public ServiceInTheHand(GattService service) : this(service, null) { }

    internal ServiceInTheHand(GattService service, Func<GattService, Task>? refreshEmptyServiceAsync)
    {
        _refreshEmptyServiceAsync = refreshEmptyServiceAsync;
        _service = service;
    }

    #endregion

    #region Public Properties

    public Guid CharacteristicUuid => _service.Uuid;

    #endregion

    #region Public Methods

    public bool Connect()
    {
        return true;
    }

    public async Task<IBLEGattCharacteristic> GetCharacteristicAsync(Guid serviceUuid)
    {
        var characteristic = await _service.GetCharacteristicAsync(serviceUuid);
        if (characteristic == null)
        {
            return null;
        }

        return new BleGattCharacteristic(characteristic);
    }

    public async Task<List<IBLEGattCharacteristic>> GetCharacteristicsAsync()
    {
        var list = await _service.GetCharacteristicsAsync();
        if ((list == null || list.Count == 0) && _refreshEmptyServiceAsync != null)
        {
            await _refreshEmptyServiceAsync(_service);
            // Read the refreshed cache through InTheHand to retain its notification handlers.
            list = await _service.GetCharacteristicsAsync();
        }
        if (list == null)
            throw new InvalidOperationException($"Could not open GATT service {CharacteristicUuid}.");

        var result = list.Select(c => new BleGattCharacteristic(c)).ToList();
        foreach (BleGattCharacteristic bleGattCharacteristicInTheHand in result)
        {
            await bleGattCharacteristicInTheHand.LoadDescriptorsAsync();
        }

        return new List<IBLEGattCharacteristic>(result);
    }

    public List<IBLEGattCharacteristic> GetCharacteristicsInternal()
    {
        throw new NotImplementedException();
    }

    #endregion
}
