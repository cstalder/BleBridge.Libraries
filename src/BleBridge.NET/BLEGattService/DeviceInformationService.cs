using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BleApi.NET;

namespace BleBridge.NET.BLEGattService
{
    public class DeviceInformationService : BLEGattService
    {
        #region Public Fields

        public static Guid CharacteristicUuid = new Guid("0000180a-0000-1000-8000-00805f9b34fb");

        #endregion

        #region Private Fields

        private IBLEGattCharacteristic _firmwareRevisionCharacteristic;
        private IBLEGattCharacteristic _hardwareRevisionCharacteristic;
        private IBLEGattCharacteristic _modelNumberCharacteristic;
        private IBLEGattCharacteristic _serialNumberCharacteristic;
        private IBLEGattCharacteristic _softwareRevisionCharacteristic;

        #endregion

        #region Public Constructors

        public DeviceInformationService(IService service)
            : base(service)
        {
        }

        #endregion

        #region Public Properties

        public override string Name => "Device Information";

        #endregion

        #region Public Methods

        public async Task<string> FirmwareRevision()
        {
            if (_firmwareRevisionCharacteristic?.IsReadable == true)
            {
                var bytes = await _firmwareRevisionCharacteristic.GetValueAsync(true);
                return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
            }

            return string.Empty;
        }

        public async Task<string> HardwareRevisionAsync()
        {
            if (_hardwareRevisionCharacteristic?.IsReadable == true)
            {
                var bytes = await _hardwareRevisionCharacteristic.GetValueAsync(false);
                return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
            }

            return string.Empty;
        }

        public async Task<string> ModelNumberAsync()
        {
            if (_modelNumberCharacteristic?.IsReadable == true)
            {
                var bytes = await _modelNumberCharacteristic.GetValueAsync(false);
                return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
            }

            return string.Empty;
        }

        public async Task<string> SerialNumberAsync()
        {
            if (_serialNumberCharacteristic?.IsReadable == true)
            {
                var bytes = await _serialNumberCharacteristic.GetValueAsync(false);
                return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
            }

            return string.Empty;
        }

        public async Task<string> SoftwareRevisionAsync()
        {
            if (_softwareRevisionCharacteristic?.IsReadable == true)
            {
                var bytes = await _softwareRevisionCharacteristic.GetValueAsync(false);
                return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
            }

            return string.Empty;
        }

        #endregion

        #region Protected Methods

        protected override async Task LoadCharacteristicsAsync()
        {
            await base.LoadCharacteristicsAsync();
            _modelNumberCharacteristic = Characteristics.Single(c => c.CharacteristicUuid.ShortUuid == (ushort)CharacteristicsNumbers.ModelNumber);
            _serialNumberCharacteristic = Characteristics.Single(c => c.CharacteristicUuid.ShortUuid == (ushort)CharacteristicsNumbers.SerialNumber);
            _hardwareRevisionCharacteristic = Characteristics.Single(c => c.CharacteristicUuid.ShortUuid == (ushort)CharacteristicsNumbers.HardwareRevision);
            _firmwareRevisionCharacteristic = Characteristics.Single(c => c.CharacteristicUuid.ShortUuid == (ushort)CharacteristicsNumbers.FirmwareRevision);
            _softwareRevisionCharacteristic = Characteristics.Single(c => c.CharacteristicUuid.ShortUuid == (ushort)CharacteristicsNumbers.SoftwareRevision);
        }

        #endregion
    }
}
