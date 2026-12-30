using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BleBridge.NET;
using PluginService = global::Plugin.BLE.Abstractions.Contracts.IService;

namespace BleBridge.Net.Plugin.BLE.BLEGattService;

public sealed class ServicePlugin : BleBridge.NET.BLEGattService.IService, IDisposable
{
    private readonly PluginService _service;
    private PluginService? _openedService;
    internal Func<PluginService, Task<PluginService>>? OpenServiceAsync { get; set; }

    public void Dispose()
    {
        if (_openedService != _service)
            _openedService?.Dispose();
        _openedService = null;
    }
    private List<IBLEGattCharacteristic>? _characteristics;

    public ServicePlugin(PluginService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    public Guid CharacteristicUuid => _service.Id;

    public async Task<List<IBLEGattCharacteristic>> GetCharacteristicsAsync()
    {
        if (_characteristics != null)
            return GetCharacteristicsInternal();

        var result = new List<IBLEGattCharacteristic>();
        if (OpenServiceAsync != null)
            _openedService ??= await OpenServiceAsync(_service);
        var service = _openedService ?? _service;
        foreach (var native in await service.GetCharacteristicsAsync())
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
