using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using BleApi.NET;
using BleBridge.NET;

namespace BleBridge.Net.InfoStaDev
{
    /// <summary>
    /// Represents a BLE GATT characteristic, wrapping the native Windows GATT API.
    /// </summary>
    public sealed class BLEGattCharacteristic : IBLEGattCharacteristic, IDisposable
    {
        #region Internal Fields

        internal IntPtr _hDevice;

        #endregion

        #region Private Fields

        private readonly BTH_LE_GATT_CHARACTERISTIC _characteristic;

        // Keep a strong reference to the native callback delegate (must NOT be collected)
        private BluetoothAPIs.PfnbluetoothGattEventCallback? _callback;

        private BLEGattValueChangedEventHandler? _notifyEvent;

        // Native event & GC handle management
        private GCHandle? _selfHandle;
        private IntPtr _eventHandle = IntPtr.Zero;
        private bool _notificationsRegistered;
        private bool _disposed;

        // Notification decoupling (native callback -> queue -> managed worker)
        private readonly ConcurrentQueue<(ushort Handle, byte[] Data)> _notifQueue = new();
        private readonly AutoResetEvent _notifSignal = new(false);
        private CancellationTokenSource? _notifCts;
        private Task? _notifWorker;

        // Basic sync for subscribe/dispose race protection
        private readonly object _sync = new();

        #endregion

        #region Internal Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BLEGattCharacteristic"/> class.
        /// </summary>
        /// <param name="hDevice">Native device handle.</param>
        /// <param name="characteristic">Native characteristic descriptor.</param>
        public BLEGattCharacteristic(IntPtr hDevice, BTH_LE_GATT_CHARACTERISTIC characteristic)
        {
            _hDevice = hDevice;
            _characteristic = characteristic;

            CharacteristicUuid = BTH_LE_UUID.Create(_characteristic.CharacteristicUuid);
            Descriptors = new List<IBLEGattDescriptor>();

            LoadDescriptors();
        }

        #endregion

        #region Public Events

        /// <inheritdoc />
        public event BLEGattValueChangedEventHandler Notification
        {
            add => _notifyEvent += value;
            remove => _notifyEvent -= value;
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the attribute handle.
        /// </summary>
        public ushort AttributeHandle => _characteristic.AttributeHandle;

        /// <summary>
        /// Gets the characteristic UUID.
        /// </summary>
        public BTH_LE_UUID CharacteristicUuid { get; }

        /// <summary>
        /// Gets the characteristic value handle.
        /// </summary>
        public ushort CharacteristicValueHandle => _characteristic.CharacteristicValueHandle;

        /// <summary>
        /// Gets the characteristic descriptors.
        /// </summary>
        public List<IBLEGattDescriptor> Descriptors { get; }

        /// <summary>
        /// Gets a value indicating whether this instance has extended properties.
        /// </summary>
        public bool HasExtendedProperties => _characteristic.HasExtendedProperties;

        /// <summary>
        /// Gets a value indicating whether this instance is broadcastable.
        /// </summary>
        public bool IsBroadcastable => _characteristic.IsBroadcastable;

        /// <summary>
        /// Gets a value indicating whether this instance is indicatable.
        /// </summary>
        public bool IsIndicatable => _characteristic.IsIndicatable;

        /// <summary>
        /// Gets a value indicating whether this instance is notifiable.
        /// </summary>
        public bool IsNotifiable => _characteristic.IsNotifiable;

        /// <summary>
        /// Gets a value indicating whether this instance is readable.
        /// </summary>
        public bool IsReadable => _characteristic.IsReadable;

        /// <summary>
        /// Gets a value indicating whether this instance is signed writable.
        /// </summary>
        public bool IsSignedWritable => _characteristic.IsSignedWritable;

        /// <summary>
        /// Gets a value indicating whether this instance is writable.
        /// </summary>
        public bool IsWritable => _characteristic.IsWritable;

        /// <summary>
        /// Gets a value indicating whether this instance is writable without response.
        /// </summary>
        public bool IsWritableWithoutResponse => _characteristic.IsWritableWithoutResponse;

        #endregion

        #region Public Methods

        /// <summary>
        /// Reloads the descriptors list.
        /// </summary>
        public Task LoadDescriptorsAsync()
        {
            ThrowIfDisposed();

            LoadDescriptors();
            return Task.CompletedTask;
        }

        /// <summary>
        /// Adds a notification (subscribe to notifications/indications for this characteristic).
        /// </summary>
        /// <returns><c>true</c> if subscription succeeded; otherwise <c>false</c>.</returns>
        public Task<bool> AddNotificationAsync()
        {
            ThrowIfDisposed();

            lock (_sync)
            {
                if (_notificationsRegistered && _eventHandle != IntPtr.Zero)
                {
                    // Already registered
                    EnsureNotificationWorker();
                    return Task.FromResult(true);
                }

                if (!IsNotifiable && !IsIndicatable)
                {
                    return Task.FromResult(false);
                }

                bool cccdWritten = false;

                // Configure Client Characteristic Configuration Descriptor (CCCD)
                foreach (var descriptor in Descriptors)
                {
                    if (descriptor is BLEGattDescriptor bleDescriptor &&
                        bleDescriptor.DescriptorType == BTH_LE_GATT_DESCRIPTOR_TYPE.ClientCharacteristicConfiguration)
                    {
                        var value = new BLEGattDescriptorValue
                        {
                            DescriptorType = BTH_LE_GATT_DESCRIPTOR_TYPE.ClientCharacteristicConfiguration
                        };

                        if (IsNotifiable)
                        {
                            value.ClientCharacteristicConfiguration_IsSubscribeToNotification = true;
                        }
                        else if (IsIndicatable)
                        {
                            value.ClientCharacteristicConfiguration_IsSubscribeToIndication = true;
                        }

                        cccdWritten = bleDescriptor.Write(value);
                    }
                }

                if (!cccdWritten)
                {
                    return Task.FromResult(false);
                }

                // Register native event callback
                var eventType = BluetoothAPIs.BTH_LE_GATT_EVENT_TYPE.CharacteristicValueChangedEvent;

                var eventRegistration = new BluetoothAPIs.BLUETOOTH_GATT_VALUE_CHANGED_EVENT_REGISTRATION
                {
                    Characteristics = new BTH_LE_GATT_CHARACTERISTIC[1],
                    NumCharacteristics = 1
                };

                // Copy the characteristic definition as expected by the API
                eventRegistration.Characteristics[0] = _characteristic;

                // Pin this instance so it can be retrieved from the native callback
                _selfHandle ??= GCHandle.Alloc(this, GCHandleType.Normal);
                IntPtr context = GCHandle.ToIntPtr(_selfHandle.Value);

                _callback = StaticMemberFun;

                var result = BluetoothAPIs.BluetoothGATTRegisterEvent(
                    _hDevice,
                    eventType,
                    ref eventRegistration,
                    _callback,
                    context,
                    out var ev,
                    0);

                if (result != 0)
                {
                    Debug.WriteLine($"BluetoothGATTRegisterEvent - Error 0x{(int)result:X}");
                    return Task.FromResult(false);
                }

                _eventHandle = ev;
                _notificationsRegistered = true;

                EnsureNotificationWorker();
                return Task.FromResult(true);
            }
        }

        /// <summary>
        /// Gets the characteristic value.
        /// </summary>
        /// <param name="forceReadFromDevice">
        /// If set to <c>true</c>, always reads from the device.
        /// If <c>false</c>, the API may serve a cached value.
        /// </param>
        /// <returns>Byte array containing the characteristic value.</returns>
        public Task<byte[]> GetValueAsync(bool forceReadFromDevice)
        {
            ThrowIfDisposed();

            var flags = forceReadFromDevice
                ? BluetoothAPIs.BLUETOOTH_GATT_FLAG_FORCE_READ_FROM_DEVICE
                : BluetoothAPIs.BLUETOOTH_GATT_FLAG_NONE;

            var value = BluetoothAPIs.BluetoothGATTGetCharacteristicValue(
                _hDevice,
                _characteristic,
                flags);

            return Task.FromResult(value.Data);
        }

        /// <summary>
        /// Performs a reliable write with the specified payload.
        /// </summary>
        /// <param name="msg">Payload to write.</param>
        /// <returns>Native status code.</returns>
        public Task<int> ReliableWriteAsync(byte[] msg)
        {
            ThrowIfDisposed();

            int result = BluetoothAPIs.BluetoothGATTReliableWrite(_hDevice, _characteristic, msg);
            return Task.FromResult(result);
        }

        /// <summary>
        /// Writes the specified payload (request/response write).
        /// </summary>
        /// <param name="msg">Payload to write.</param>
        /// <returns>Native status code.</returns>
        public int Write(byte[] msg)
        {
            ThrowIfDisposed();

            return BluetoothAPIs.BluetoothGATTWrite(_hDevice, _characteristic, msg);
        }

        bool IBLEGattCharacteristic.IsReadable => _characteristic.IsReadable;

        /// <summary>
        /// Writes the specified payload without response.
        /// </summary>
        /// <param name="msg">Payload to write.</param>
        /// <returns>Native status code.</returns>
        public Task<int> WriteWithoutResponseAsync(byte[] msg)
        {
            ThrowIfDisposed();

            int result = BluetoothAPIs.BluetoothGATTWrite(_hDevice, _characteristic, msg);
            return Task.FromResult(result);
        }

        /// <summary>
        /// Synchronous wrapper for subscribing to notifications.
        /// </summary>
        public void SubscribeToNotifications()
        {
            ThrowIfDisposed();

            // AddNotificationAsync is synchronous internally,
            // so this does not actually block an async operation.
            var success = AddNotificationAsync().GetAwaiter().GetResult();
            if (!success)
            {
                Debug.WriteLine("SubscribeToNotifications failed.");
            }
        }

        #endregion

        #region Internal Methods

        /// <summary>
        /// Raises the notification event for this characteristic (managed side).
        /// </summary>
        /// <param name="attributeHandle">Changed attribute handle.</param>
        /// <param name="value">Updated value.</param>
        internal void Notify(ushort attributeHandle, byte[] value)
        {
            var handlers = _notifyEvent;
            if (handlers == null)
            {
                return;
            }

            try
            {
                // Fast path: direct delegate invocation (no reflection / DynamicInvoke)
                handlers(_hDevice, this, attributeHandle, value);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[BLEGattCharacteristic.Notify] Handler failed: {ex}");
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Loads the descriptors from the native API.
        /// </summary>
        private void LoadDescriptors()
        {
            Descriptors.Clear();

            var desc = BluetoothAPIs.BluetoothGATTGetDescriptors(_hDevice, _characteristic);
            foreach (var descriptor in desc)
            {
                Descriptors.Add(new BLEGattDescriptor(_hDevice, descriptor));
            }
        }

        /// <summary>
        /// Starts (if needed) the managed worker that drains notifications from the queue.
        /// </summary>
        private void EnsureNotificationWorker()
        {
            if (_notifWorker != null)
                return;

            _notifCts = new CancellationTokenSource();
            var token = _notifCts.Token;

            _notifWorker = Task.Run(() =>
            {
                try
                {
                    while (!token.IsCancellationRequested)
                    {
                        _notifSignal.WaitOne(250);

                        while (!token.IsCancellationRequested && _notifQueue.TryDequeue(out var item))
                        {
                            Notify(item.Handle, item.Data);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[BLEGattCharacteristic.NotifWorker] crashed: {ex}");
                }
            }, token);
        }

        /// <summary>
        /// Stops the managed notification worker.
        /// </summary>
        private void StopNotificationWorker()
        {
            try
            {
                _notifCts?.Cancel();
                _notifSignal.Set();

                if (_notifWorker != null)
                {
                    _notifWorker.Wait(500);
                }
            }
            catch
            {
                // ignore
            }
            finally
            {
                _notifCts?.Dispose();
                _notifCts = null;
                _notifWorker = null;
            }
        }

        /// <summary>
        /// Throws <see cref="ObjectDisposedException"/> if this instance has been disposed.
        /// </summary>
        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(BLEGattCharacteristic));
            }
        }

        #endregion

        #region Private Static Methods

        /// <summary>
        /// Static callback invoked by the native GATT API when a characteristic value changes.
        /// IMPORTANT: Keep this callback ultra-fast; enqueue and return.
        /// </summary>
        private static void StaticMemberFun(
            BluetoothAPIs.BTH_LE_GATT_EVENT_TYPE eventType,
            ref BluetoothAPIs.BLUETOOTH_GATT_VALUE_CHANGED_EVENT eventOutParameter,
            IntPtr context)
        {
            if (context == IntPtr.Zero)
            {
                return;
            }

            try
            {
                var handle = GCHandle.FromIntPtr(context);
                if (handle.Target is not BLEGattCharacteristic target)
                {
                    return;
                }

                if (target._disposed)
                {
                    return;
                }

                var valueChanged = eventOutParameter;
                var characteristicValue = new BTH_LE_GATT_CHARACTERISTIC_VALUE(valueChanged.CharacteristicValue);

                if (characteristicValue.DataSize == 0)
                {
                    return;
                }

                var data = characteristicValue.Data;
                if (data == null || data.Length == 0)
                {
                    return;
                }

                // Defensive copy to avoid any lifetime/reuse issues from native buffer wrappers
                var dataCopy = new byte[data.Length];
                Buffer.BlockCopy(data, 0, dataCopy, 0, dataCopy.Length);

                // Enqueue and signal; do NOT call handlers directly on native callback thread
                target._notifQueue.Enqueue((valueChanged.ChangedAttributeHandle, dataCopy));
                target._notifSignal.Set();
            }
            catch (Exception ex)
            {
                Trace.WriteLine("BLEGattCharacteristic callback error: " + ex);
            }
        }

        #endregion

        #region IDisposable

        /// <summary>
        /// Releases native resources and unregisters any active GATT events.
        /// </summary>
        public void Dispose()
        {
            lock (_sync)
            {
                if (_disposed)
                {
                    return;
                }

                _disposed = true;
            }

            // Stop worker first (so it won't call handlers while we unregister/free)
            StopNotificationWorker();

            // Unregister native event if it was registered
            if (_notificationsRegistered && _eventHandle != IntPtr.Zero)
            {
                try
                {
                    BluetoothAPIs.BluetoothGATTUnregisterEvent(_eventHandle, 0);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"BluetoothGATTUnregisterEvent failed: {ex}");
                }

                _eventHandle = IntPtr.Zero;
                _notificationsRegistered = false;
            }

            // Free GCHandle if allocated
            if (_selfHandle is { IsAllocated: true } handle)
            {
                handle.Free();
                _selfHandle = null;
            }

            // Keep _callback reference until disposed (field stays alive anyway)
            _callback = null;

            // Note: _hDevice lifetime is assumed to be owned elsewhere
            // and must be closed by the higher-level device object.
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}
