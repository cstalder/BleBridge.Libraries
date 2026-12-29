using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BleApi.NET;

namespace BleBridge.NET.BLEGattService
{
    public class KETTLERService : BLEGattService
    {
        private readonly IRandomizer _randomizer;

        #region Public Fields

        public static Guid CharacteristicUuid = new Guid("638af000-7bde-3e25-ffc5-9de9b2a0197a");

        #endregion

        #region Private Fields
        private static readonly Guid StatusFlagsUUID = Guid.Parse("638A1103-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid SessionKeyUUID = Guid.Parse("638A1104-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid SecuredCommandUUID = Guid.Parse("638A1105-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid RPMUUID = Guid.Parse("638A1002-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid PowerActualValueUUID = Guid.Parse("638A1003-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid SpeedActualValueUUID = Guid.Parse("638A1004-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid SpeedTargetValueUUID = Guid.Parse("638A1005-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid DistanceUUID = Guid.Parse("638A1008-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid GearShiftsUUID = Guid.Parse("638A100C-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid DeviceNameUUID = Guid.Parse("638A100D-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid PowerTargetValueUUID = Guid.Parse("638A100E-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid ButtonsUUID = Guid.Parse("638A1010-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid BrakeLevelUUID = Guid.Parse("638A1001-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid DeviceTypeUUID = Guid.Parse("638A100B-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid EnergyUUID = Guid.Parse("638A100A-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid InclineActualValueUUID = Guid.Parse("638A1007-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid InclineTargetValueUUID = Guid.Parse("638A1006-7BDE-3E25-FFC5-9DE9B2A0197A");
        private static readonly Guid OdoMeterUUID = Guid.Parse("638A1009-7BDE-3E25-FFC5-9DE9B2A0197A");
        private readonly IBLEDeviceCryptor _cryptor;
        private IBLEGattCharacteristic? _brakeLevelCharacteristic;
        private IBLEGattCharacteristic? _buttonsCharacteristic;
        private IBLEGattCharacteristic? _currentInclineCharacteristic;
        private IBLEGattCharacteristic? _currentPowerCharacteristic;
        private IBLEGattCharacteristic? _currentSpeedCharacteristic;
        private IBLEGattCharacteristic? _deviceNameCharacteristic;
        private IBLEGattCharacteristic? _deviceTypeCharacteristic;
        private IBLEGattCharacteristic? _distanceCharacteristic;
        private IBLEGattCharacteristic? _energyCharacteristic;
        private IBLEGattCharacteristic? _gearShiftsCharacteristic;
        private IBLEGattCharacteristic? _inclineCharacteristic;
        private IBLEGattCharacteristic? _odoMeterCharacteristic;
        private IBLEGattCharacteristic? _powerCharacteristic;
        private IBLEGattCharacteristic? _rpmCharacteristic;
        private IBLEGattCharacteristic? _securedCommandCharacteristic;
        private IBLEGattCharacteristic? _sessionKeyCharacteristic;
        private IBLEGattCharacteristic? _speedCharacteristic;
        private IBLEGattCharacteristic? _statusFlagsCharacteristic;


        ////static {
        ////    o.put("638A1103-7BDE-3E25-FFC5-9DE9B2A0197A", "K_STAT");
        ////    o.put("638A1104-7BDE-3E25-FFC5-9DE9B2A0197A", "K_SESS");
        ////    o.put("638A1105-7BDE-3E25-FFC5-9DE9B2A0197A", "K_SCMD");
        ////    o.put("638A1002-7BDE-3E25-FFC5-9DE9B2A0197A", "K_CAT");
        ////    o.put("638A1003-7BDE-3E25-FFC5-9DE9B2A0197A", "K_APWR");
        ////    o.put("638A1004-7BDE-3E25-FFC5-9DE9B2A0197A", "K_ASPD");
        ////    o.put("638A1005-7BDE-3E25-FFC5-9DE9B2A0197A", "K_TSPD");
        ////    o.put("638A1008-7BDE-3E25-FFC5-9DE9B2A0197A", "K_DST");
        ////    o.put("638A100C-7BDE-3E25-FFC5-9DE9B2A0197A", "K_GSFT");
        ////    o.put("638A100D-7BDE-3E25-FFC5-9DE9B2A0197A", "K_DNME");
        ////    o.put("638A100E-7BDE-3E25-FFC5-9DE9B2A0197A", "K_TPWR");
        ////    o.put("638A1010-7BDE-3E25-FFC5-9DE9B2A0197A", "K_BUT");
        ////    o.put("00002a5b-0000-1000-8000-00805f9b34fb", "CSC_M");
        ////    o.put("00002902-0000-1000-8000-00805f9b34fb", "C_CONF");
        ////}

        private bool writeError;

        #endregion

        #region Internal Constructors

        internal KETTLERService(IService service, IBLEDeviceCryptor cryptor, IRandomizer randomizer)
            : base(service, true)
        {
            _randomizer = randomizer ?? throw new ArgumentNullException(nameof(randomizer));
            _cryptor = cryptor;
        }

        internal KETTLERService(IService service)
            : base(service, true)
        {
            _randomizer = new RandomizerStaDev();
            _cryptor = new BLEDeviceCryptor();
        }

        #endregion

        #region Public Properties

        public IBLEGattCharacteristic BrakeLevelCharacteristic => _brakeLevelCharacteristic;

        public IBLEGattCharacteristic ButtonsCharacteristic => _buttonsCharacteristic;

        public IBLEGattCharacteristic CurrentInclineCharacteristic => _currentInclineCharacteristic;

        public IBLEGattCharacteristic CurrentPowerCharacteristic => _currentPowerCharacteristic;

        public IBLEGattCharacteristic CurrentSpeedCharacteristic => _currentSpeedCharacteristic;

        public IBLEGattCharacteristic DistanceCharacteristic => _distanceCharacteristic;

        public IBLEGattCharacteristic EnergyCharacteristic => _energyCharacteristic;

        public IBLEGattCharacteristic GearShiftsCharacteristic => _gearShiftsCharacteristic;

        // Properties
        public bool HasWriteError =>
            this.writeError;

        public IBLEGattCharacteristic InclineCharacteristic => _inclineCharacteristic;

        public IBLEGattCharacteristic OdoMeterCharacteristic => _odoMeterCharacteristic;

        public IBLEGattCharacteristic PowerCharacteristic => _powerCharacteristic;

        public IBLEGattCharacteristic RPMCharacteristic => _rpmCharacteristic;

        public IBLEGattCharacteristic SpeedCharacteristic => _speedCharacteristic;

        public IBLEGattCharacteristic StatusFlagsCharacteristic => _statusFlagsCharacteristic;

        #endregion

        #region Public Methods

        public async Task<int> BrakeLevelAsync()
        {
            if (_brakeLevelCharacteristic?.IsReadable == true)
            {
                return (await _brakeLevelCharacteristic.GetValueAsync(true))[0];
            }

            return 0;
        }

        public async Task<double> CurrentInclineAsync()
        {
            if (_currentInclineCharacteristic?.IsReadable == true)
            {
                return (((double)((short)Helper.ShortFromBytes(await _currentInclineCharacteristic.GetValueAsync(true))) / 10.0));
            }

            return 0.0;
        }

        public static (int PowerSteps, bool Reset, int Left, int Right) DecodeButtons(byte[] value)
        {
            if (value.Length > 0 && value[0] != 0)
                return (value[0] < 127 ? value[0] : value[0] - 256, false, 0, 0);
            if (value.Length > 1 && value[1] == 1)
                return (0, true, 0, 0);
            if (value.Length > 4 && (value[4] == 1 || value[4] == 255))
                return (0, false, (sbyte)value[4], 0);
            if (value.Length > 5 && (value[5] == 1 || value[5] == 255))
                return (0, false, 0, (sbyte)value[5]);

            return default;
        }

        public static int DecodeCurrentPower(byte[] value) => (short)Helper.ShortFromBytes(value);
        public static double DecodeCurrentSpeed(byte[] value) => (short)Helper.ShortFromBytes(value) / 10.0;
        public static double DecodeCadence(byte[] value) => (short)Helper.ShortFromBytes(value) / 10.0;

        public async Task<int> CurrentPowerAsync()
        {
            if (_currentPowerCharacteristic?.IsReadable == true)
            {
                var value = DecodeCurrentPower(await _currentPowerCharacteristic.GetValueAsync(true));
                Debug.WriteLine($"BLE:: characteristic update: acutal power : {value}");
                return value;
            }

            return 0;
        }

        public async Task<double> CurrentSpeedAsync()
        {
            if (_currentSpeedCharacteristic?.IsReadable == true)
            {
                return DecodeCurrentSpeed(await _currentSpeedCharacteristic.GetValueAsync(true));
            }

            return 0.0;
        }

        public async Task<string> DeviceNameAsync()
        {
            byte[] bytes = await _deviceNameCharacteristic?.GetValueAsync(false);
            if (bytes != null)
            {
                return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
            }

            return "";
        }

        public async Task<string> DeviceTypeAsync()
        {
            if (_deviceTypeCharacteristic?.IsReadable == true)
            {
                byte[] bytes = await _deviceTypeCharacteristic.GetValueAsync(true);
                return Encoding.UTF8.GetString(bytes, 0, 1);
            }

            return "";
        }

        public async Task<int> DistanceAsync()
        {
            if (_distanceCharacteristic?.IsReadable == true)
            {
                return (int)Helper.IntFromBytes(await _distanceCharacteristic.GetValueAsync(true));
            }

            return 0;
        }

        public async Task<double> DistanceKMAsync() =>
            ((double)(await this.DistanceAsync())) / 0x3e8;

        public async Task<int> EnergyAsync()
        {
            if (_energyCharacteristic?.IsReadable == true)
            {
                return (short)Helper.ShortFromBytes(await _energyCharacteristic.GetValueAsync(true));
            }

            return 0;
        }

        public async Task<byte[]> GearShiftsAsync()
        {
            if (_gearShiftsCharacteristic?.IsReadable == true)
            {
                return await _gearShiftsCharacteristic.GetValueAsync(true);
            }

            return null;
        }

        public async Task<double> InclineAsync()
        {
            if (_inclineCharacteristic?.IsReadable == true)
            {
                return (((double)((short)Helper.ShortFromBytes(await _inclineCharacteristic.GetValueAsync(true)))) / 10.0);
            }

            return 0.0;
        }

        public async Task<int> OdoMeterAsync()
        {
            if (_odoMeterCharacteristic?.IsReadable == true)
            {
                return (int)Helper.IntFromBytes(await _odoMeterCharacteristic.GetValueAsync(true));
            }

            return 0;
        }

        public async Task<int> PowerAsync()
        {
            if (_powerCharacteristic?.IsReadable == true)
            {
                return Helper.ShortFromBytes(await _powerCharacteristic.GetValueAsync(true));
            }

            return 0;
        }

        public async Task<double> RPMAsync()
        {
            if (_rpmCharacteristic?.IsReadable == true)
            {
                return DecodeCadence(await _rpmCharacteristic.GetValueAsync(true));
            }

            return 0.0;
        }

        public async Task<bool> SecuredCommandKettlerAsync(KETTLERSecuredCommands cmd)
        {
            byte[] data = new byte[0x10];
            ushort num = (ushort)cmd;
            byte[] sessionKey = await _securedCommandCharacteristic.GetValueAsync(true);
            Debug.WriteLine($"BLE:: characteristic update: key : {sessionKey}");
            if (sessionKey == null)
            {
                sessionKey = await SessionKeyAsync();
            }

            if (sessionKey == null)
            {
                return false;
            }

            data[0] = 0;
            data[1] = (byte)num;
            data[2] = sessionKey[1];
            data[3] = sessionKey[0];
            for (int i = 4; i < 0x10; i++)
            {
                data[i] = (byte)_randomizer.Next(1, 0xff);
            }

            byte[] key = new byte[] { 75, 97, 108, 78, 104, 121, 97, 119, 116, 73, 107, 57, 0, 0, 0, 0};
            _cryptor.SetKey(key);
            Debug.WriteLine($"Kettler :: handshake data raw:       {key}");
            byte[] msg = _cryptor.Encrypt(data, 0, data.Length);
            Debug.WriteLine($"Kettler :: handshake data encrypted: {msg}");

            return (_securedCommandCharacteristic.Write(msg) == 0);
        }

        public async Task<byte[]> SessionKeyAsync()
        { 
            var value = await _sessionKeyCharacteristic.GetValueAsync(true);
            Debug.WriteLine($"BLE:: characteristic update: sc : {value}");
            return value;
        }

        public Task SetBrakeLevelAsync(int value)
        {
            if (_brakeLevelCharacteristic == null || !_brakeLevelCharacteristic.IsWritable)
            {
                byte[] bytes = BitConverter.GetBytes(((ushort)value));
                writeError = _brakeLevelCharacteristic.Write(bytes) != 0;
            }

            return Task.CompletedTask;
        }

        public async Task SetCurrentSpeedAsync(double value)
        {
            if (_speedCharacteristic.IsWritable)
            {
                byte[] bytes = BitConverter.GetBytes((ushort)((ushort)Math.Round((double)(value * 10.0))));
                this.writeError = await _speedCharacteristic.WriteWithoutResponseAsync(bytes) != 0;
            }
        }

        public async Task SetInclinedAsync(double value)
        {
            byte[] bytes = BitConverter.GetBytes((short)((short)value));
            writeError = await _inclineCharacteristic.ReliableWriteAsync(bytes) != 0;
        }

        public int LastPowerWriteStatus { get; private set; }

        public async Task SetPowerAsync(int value)
        {
            if (value < 25)
                value = 25;

            if (value > 600)
                value = 600;

            byte[] bytes = BitConverter.GetBytes((ushort)value);
            if (_powerCharacteristic.IsWritable)
            {
                LastPowerWriteStatus = await _powerCharacteristic.ReliableWriteAsync(bytes);
                writeError = LastPowerWriteStatus != 0;
            }
            else if (_powerCharacteristic.IsWritableWithoutResponse)
            {
                LastPowerWriteStatus = await _powerCharacteristic.WriteWithoutResponseAsync(bytes);
                writeError = LastPowerWriteStatus != 0;
            }
        }

        public async Task SetSpeedAsync(double value)
        {
            if (_speedCharacteristic.IsWritable)
            {
                byte[] bytes = BitConverter.GetBytes((ushort)((ushort)value));
                writeError = await _speedCharacteristic.ReliableWriteAsync(bytes) != 0;
            }
        }

        public async Task<double> SpeedAsync()
        {
            if (_speedCharacteristic?.IsReadable == true)
            {
                return (((double)((short)Helper.ShortFromBytes(await _speedCharacteristic.GetValueAsync(true)))) / 10.0);
            }

            return 0.0;
        }

        public async Task<uint> StatusFlagsAsync()
        {
            if (_statusFlagsCharacteristic?.IsReadable == true)
            {
                return Helper.IntFromBytes(await _statusFlagsCharacteristic.GetValueAsync(true));
            }

            return 0;
        }

        #endregion

        #region Protected Methods

        protected override async Task LoadCharacteristicsAsync()
        {
            await base.LoadCharacteristicsAsync();
            _deviceNameCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == DeviceNameUUID);
            _deviceTypeCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == DeviceTypeUUID);
            _securedCommandCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == SecuredCommandUUID);
            _sessionKeyCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == SessionKeyUUID);
            _rpmCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == RPMUUID);
            _brakeLevelCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == BrakeLevelUUID);
            _currentPowerCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == PowerActualValueUUID);
            _powerCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == PowerTargetValueUUID);
            _currentSpeedCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == SpeedActualValueUUID);
            _speedCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == SpeedTargetValueUUID);
            _currentInclineCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == InclineActualValueUUID);
            _inclineCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == InclineTargetValueUUID);
            _distanceCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == DistanceUUID);
            _odoMeterCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == OdoMeterUUID);
            _energyCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == EnergyUUID);
            _statusFlagsCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == StatusFlagsUUID);
            _gearShiftsCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == GearShiftsUUID);
            _buttonsCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.LongUuid == ButtonsUUID);
        }

        #endregion
    }
}
