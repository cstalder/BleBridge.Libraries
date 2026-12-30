# BleBridge.Net.Plugin.BLE

Adaptateur .NET Standard 2.1 pour Plugin.BLE 3.2.0-beta.1. L’application doit
cibler une plateforme prise en charge par Plugin.BLE et obtenir les autorisations
Bluetooth avant le scan.

## Lister les appareils appairés dans RacerSBridge

Le bridge utilise `IBLEDeviceDiscovery` sans scan de proximité. L’initialisation
énumère les services. Appeler `await service.ConnectAsync()` sur les services
utilisés pour charger leurs caractéristiques.

```csharp
using BleBridge.NET.BleDevice;
using BleBridge.Net.Plugin.BLE;

IBLEDeviceDiscovery discovery = new BLEDeviceDiscovery();
var devices = await discovery.DiscoverAsync();
```

## Découvrir les services par scan de proximité

```csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using BleBridge.Net.Plugin.BLE;
using BleBridge.Net.Plugin.BLE.BleDevice;
using Plugin.BLE;

static async Task ListServicesAsync(string deviceName)
{
    var adapter = CrossBluetoothLE.Current.Adapter;
    var devices = await BledDevicesHelper.ScanAsync(adapter);
    var device = devices.FirstOrDefault(item => item.Name == deviceName);
    if (device == null)
        return;

    await using var session = new BleDevicePlugin(adapter, device);
    await session.InitializeAsync();
    foreach (var service in session.Services)
        Console.WriteLine($"{service.Name} ({service.CharacteristicUuid})");
}
```

Pour recevoir les notifications, conserver la session pendant toute la durée
de l’abonnement. La fermeture de la session déconnecte uniquement les appareils
que cette session a connectés. Privilégier les méthodes asynchrones sur le
thread de l’interface graphique. La méthode synchrone `Write` peut le bloquer.

`ReliableWriteAsync` correspond à une écriture avec réponse GATT, sans
transaction en plusieurs étapes.
