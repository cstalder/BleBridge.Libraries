using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using BleApi.Discover.net;
using BleApi.Discover.net.DataContracts;
using BleApi.NET;
using BleBridge.NET;
using BleBridge.NET.BleDevice;
using BleBridge.NET.BLEGattService;
using BleBridge.Net.InfoStaDev.BLEGattService;

namespace BleBridge.Net.InfoStaDev.BleDevice
{
    public class BLEDevice : IBLEDevice
    {
        #region Private Fields

        private readonly BthLeDeviceInfo _deviceInfo;

        private IntPtr _bleHandle;
        private bool _isInitialized;

        #endregion

        #region Public Constructors

        public BLEDevice(BthLeDeviceInfo deviceInfo)
        {
            _deviceInfo = deviceInfo;
            Services = new List<BleBridge.NET.BLEGattService.BLEGattService>();
        }

        #endregion

        #region Public Properties

        public IntPtr BLEHandle => _bleHandle;

        public List<BleBridge.NET.BLEGattService.BLEGattService> Services { get; }

        #endregion

        #region Public Methods

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        /// <returns></returns>
        public Task<bool> InitializeAsync()
        {
            _isInitialized = false;
            if (!CreateFile())
                return Task.FromResult(false);

            try
            {
                UpdateService();
                _isInitialized = true;
            }
            finally
            {
                CloseBleHandle();
            }

            return Task.FromResult(_isInitialized);
        }

        public Task<bool> IsConnectedAsync() => Task.FromResult(_isInitialized);

        public void Dispose()
        {
            _isInitialized = false;
            CloseBleHandle();
            foreach (var service in Services)
                service.Dispose();
            Services.Clear();
        }

        #endregion

        #region Private Methods

        private bool CreateFile()
        {
            _bleHandle = Kernel32Api.CreateFileW(
                _deviceInfo.DevicePath,
                FileAccess.Read | FileAccess.Write,
                FileShare.ReadWrite,
                IntPtr.Zero,
                FileMode.Open,
                0,
                IntPtr.Zero);

            int error = Marshal.GetLastWin32Error();
            if (error != 0)
            {
                Debug.WriteLine($"Errorcode {error} during Call CreateFileW");
            }

            if (_bleHandle == Kernel32Api.INVALID_HANDLE_VALUE)
            {
                return false;
            }

            return true;
        }

        private void UpdateService()
        {
            Debug.WriteLine($"Nom: {_deviceInfo.PropertyFriendlyName}, Id: {_deviceInfo.PropertyContainerId}");

            IList<BTH_LE_GATT_SERVICE> interfaces = BluetoothAPIs.BluetoothGATTGetServices(_bleHandle);
            Services.Clear();
            foreach (var interfaceService in interfaces.ToList())
            {
                Guid uuid = BTH_LE_UUID.Create(interfaceService.ServiceUuid).LongUuid;
                foreach (BthLeDeviceInfo bthLeDeviceInfo in SetupApiHelper.GetAllBLEDevices(uuid).Where(b => b.PropertyBTAddress == _deviceInfo.PropertyBTAddress))
                {
                    var device = new ServicePInvoke(bthLeDeviceInfo.DevicePath);
                    var isConnected = device.Connect();
                    if (isConnected)
                        Debug.WriteLine($"    Service: {AllGattServices.lookup(uuid)} is Connected");
                    else
                        Debug.WriteLine($"    Service: {AllGattServices.lookup(uuid)} is not connected");
                    Services.Add(BLEGattServiceFactory.Factory(device));
                }
            }
        }

        public void CloseBleHandle()
        {
            if (_bleHandle != IntPtr.Zero && _bleHandle != new IntPtr(-1))
            {
                bool result = Kernel32Api.CloseHandle(_bleHandle);
                if (!result)
                {
                    int errorCode = Marshal.GetLastWin32Error();
                    Debug.WriteLine($"CloseHandle failed: {errorCode}");
                }

                _bleHandle = IntPtr.Zero;
            }
        }

        #endregion
    }
}
