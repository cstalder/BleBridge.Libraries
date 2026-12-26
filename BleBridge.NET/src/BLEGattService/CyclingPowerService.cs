using System;
using System.Linq;
using System.Threading.Tasks;
using BleApi.NET;

namespace BleBridge.NET.BLEGattService
{
    ////🩺 Cycling Power Service(CPS)
    ////Nom officiel : Cycling Power
    ////Type : Service standardisé Bluetooth SIG
    ////UUID 16 bits : 0x1818
    ////UUID complet(128 bits) : 00001818-0000-1000-8000-00805f9b34fb
    ////Catégorie : Sport/Fitness
    ////Objectif : Fournir des mesures de puissance en watts, y compris la force appliquée sur les pédales, l’équilibre gauche/droite, et des infos supplémentaires liées au pédalage.
    public class CyclingPowerService : BLEGattService
    {
        #region Public Fields

        public static Guid CharacteristicUuid = new Guid("00001818-0000-1000-8000-00805f9b34fb");

        #endregion

        #region Private Fields

        private IBLEGattCharacteristic _sensorCharacteristic;
        private IBLEGattCharacteristic _cyclingPowerMeasurementCharacteristic;
        private IBLEGattCharacteristic _cyclingPowerVectorCharacteristic;
        private IBLEGattCharacteristic _cyclingPowerControlPointCharacteristic;
        private IBLEGattCharacteristic _cyclingPowerFeatureCharacteristic;

        #endregion

        #region Public Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="HeartRateService" /> class.
        /// </summary>
        /// <param name="devicePath">The device path.</param>
        /// <param name="containerId">The container identifier.</param>
        public CyclingPowerService(IService service)
            : base(service)
        {
        }

        #endregion

        #region Public Properties

        public override string Name => "Cycling Power";

        /// <summary>
        /// Gets the pulse characteristic.
        /// </summary>
        /// <value>
        /// The pulse characteristic.
        /// </value>
        public async Task<byte[]> PowerAsync()
        {
            if (_cyclingPowerFeatureCharacteristic?.IsReadable == true)
            {
                return await _cyclingPowerFeatureCharacteristic.GetValueAsync(true);
            }

            return null;
        }

        ////Cycling Power Feature(0x2A65)
        ////    → Indique les fonctionnalités supportées(mesure de couple, d’équilibre, etc.)
        public IBLEGattCharacteristic CyclingPowerFeatureCharacteristic => _cyclingPowerFeatureCharacteristic;

        ////Cycling Power Measurement(0x2A63)
        ////    → Donne la puissance instantanée(en watts) et d’autres infos comme :
        ////Équilibre gauche/droite
        ////    Cadence
        ////Force ou couple appliqué
        public IBLEGattCharacteristic CyclingPowerMeasurementCharacteristic => _cyclingPowerMeasurementCharacteristic;

        ////Sensor Location(0x2A5D)
        ////    → Emplacement du capteur(pédale gauche, pédale droite, manivelle…)
        public IBLEGattCharacteristic SensorCharacteristic => _sensorCharacteristic;
        public IBLEGattCharacteristic CyclingPowerVectorCharacteristic => _cyclingPowerVectorCharacteristic;

        ////Cycling Power Control Point(0x2A66)
        ////    → Pour envoyer des commandes au capteur(calibration zéro offset, etc.)
        public IBLEGattCharacteristic CyclingPowerControlPointCharacteristic => _cyclingPowerControlPointCharacteristic;

        #endregion

        #region Protected Methods

        protected override async Task LoadCharacteristicsAsync()
        {
            await base.LoadCharacteristicsAsync();
            _cyclingPowerFeatureCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.ShortUuid == (ushort)CharacteristicsNumbers.CyclingPowerFeature);
            _cyclingPowerMeasurementCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.ShortUuid == (ushort)CharacteristicsNumbers.CyclingPowerMeasurement);
            _sensorCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.ShortUuid == (ushort)CharacteristicsNumbers.SensorLocation);
            _cyclingPowerVectorCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.ShortUuid == (ushort)CharacteristicsNumbers.CyclingPowerVector);
            _cyclingPowerControlPointCharacteristic = Characteristics.SingleOrDefault(c => c.CharacteristicUuid.ShortUuid == (ushort)CharacteristicsNumbers.CyclingPowerControlPoint);
        }

        #endregion
    }
}
