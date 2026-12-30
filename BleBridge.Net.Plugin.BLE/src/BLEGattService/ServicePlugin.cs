using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BleBridge.NET;
using PluginService = global::Plugin.BLE.Abstractions.Contracts.IService;
namespace BleBridge.Net.Plugin.BLE.BLEGattService;

public sealed class ServicePlugin : BleBridge.NET.BLEGattService.IService, IDisposable
{
    private readonly PluginService _service;
    private readonly Func<Guid, Task>? _prepareServiceAsync;
    private List<IBLEGattCharacteristic>? _characteristics;

    public ServicePlugin(PluginService service, Func<Guid, Task>? prepareServiceAsync = null)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _prepareServiceAsync = prepareServiceAsync;
    }

    public Guid CharacteristicUuid => _service.Id;

    public void Dispose() { }

    public async Task<List<IBLEGattCharacteristic>> GetCharacteristicsAsync()
    {
        if (_characteristics != null)
            return GetCharacteristicsInternal();

        var result = new List<IBLEGattCharacteristic>();
        if (_prepareServiceAsync != null)
            await _prepareServiceAsync(CharacteristicUuid);
        foreach (var native in await _service.GetCharacteristicsAsync())
        {
            var characteristic = new BleGattCharacteristic(native);
            await characteristic.LoadDescriptorsAsync();
            result.Add(characteristic);
        }
        _characteristics = result;
        return GetCharacteristicsInternal();
    }

    public List<IBLEGattCharacteristic> GetCharacteristicsInternal() =>
        _characteristics == null ? new List<IBLEGattCharacteristic>() : new List<IBLEGattCharacteristic>(_characteristics);

    public async Task<IBLEGattCharacteristic> GetCharacteristicAsync(Guid serviceUuid)
    {
        var characteristics = await GetCharacteristicsAsync();
        return characteristics.Find(item => item.CharacteristicUuid.LongUuid == serviceUuid);
    }
}
