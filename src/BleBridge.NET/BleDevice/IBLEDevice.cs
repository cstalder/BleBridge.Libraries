using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BleBridge.NET.BleDevice;

/// <summary>Represents a BLE device session that can be initialized and released.</summary>
public interface IBLEDevice : IDisposable
{
    /// <summary>Discovers the device's services and prepares them for use.</summary>
    Task<bool> InitializeAsync();

    List<BLEGattService.BLEGattService> Services { get; }

    /// <summary>Returns whether the adapter currently considers the device session connected.</summary>
    Task<bool> IsConnectedAsync();
}
