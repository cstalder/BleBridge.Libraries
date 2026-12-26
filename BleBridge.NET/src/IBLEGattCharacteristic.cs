using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BleApi.NET;

namespace BleBridge.NET;

public interface IBLEGattCharacteristic : IDisposable
{
    #region Public Events

    event BLEGattValueChangedEventHandler Notification;

    #endregion

    #region Public Properties

    BTH_LE_UUID CharacteristicUuid { get; }

    /// <summary>
    /// Gets the descriptors.
    /// </summary>
    /// <value>
    /// The descriptors.
    /// </value>
    List<IBLEGattDescriptor> Descriptors { get; }

    /// <summary>
    /// Gets a value indicating whether this instance is broadcastable.
    /// </summary>
    /// <value>
    /// <c>true</c> if this instance is broadcastable; otherwise, <c>false</c>.
    /// </value>
    bool IsBroadcastable { get; }

    /// <summary>
    /// Gets a value indicating whether this instance is indicatable.
    /// </summary>
    /// <value>
    /// <c>true</c> if this instance is indicatable; otherwise, <c>false</c>.
    /// </value>
    bool IsIndicatable { get; }

    /// <summary>
    /// Gets a value indicating whether this instance is notifiable.
    /// </summary>
    /// <value>
    /// <c>true</c> if this instance is notifiable; otherwise, <c>false</c>.
    /// </value>
    bool IsNotifiable { get; }

    /// <summary>
    /// Gets a value indicating whether this instance is readable.
    /// </summary>
    /// <value>
    /// <c>true</c> if this instance is readable; otherwise, <c>false</c>.
    /// </value>
    bool IsReadable { get; }

    /// <summary>
    /// Gets a value indicating whether this instance is writable.
    /// </summary>
    /// <value>
    /// <c>true</c> if this instance is writable; otherwise, <c>false</c>.
    /// </value>
    bool IsWritable { get; }

    /// <summary>
    /// Gets a value indicating whether this instance is writable without response.
    /// </summary>
    /// <value>
    /// <c>true</c> if this instance is writable without response; otherwise, <c>false</c>.
    /// </value>
    bool IsWritableWithoutResponse { get; }

    #endregion

    #region Public Methods

    Task<bool> AddNotificationAsync();

    Task<byte[]> GetValueAsync(bool readFromDevice);

    Task LoadDescriptorsAsync();

    Task<int> ReliableWriteAsync(byte[] bytes);

    int Write(byte[] msg);

    Task<int> WriteWithoutResponseAsync(byte[] bytes);

    #endregion
}
