using System;
using System.Linq;
using System.Threading.Tasks;
using BleApi.NET;

namespace BleBridge.NET.BLEGattService
{
    //// 📡 Cycling Speed and Cadence(CSC) Service
    //// Nom officiel : Cycling Speed and Cadence
    //// Type : Service standardisé Bluetooth SIG
    //// UUID 16 bits : 0x1816
    //// UUID complet(128 bits) : 00001816-0000-1000-8000-00805f9b34fb
    //// Catégorie : Sport/Fitness
    //// Objectif : Fournir des mesures de vitesse et de cadence de pédalage provenant de capteurs de vélo(capteur de roue et/ou capteur de pédalier).
    //// 🔑 Caractéristiques associées :
    //// CSC Measurement(0x2A5B) → Données de vitesse et cadence
    //// CSC Feature(0x2A5C) → Fonctionnalités supportées(capteur roue/pédale)
    //// Sensor Location(0x2A5D) → Position du capteur(roue avant, pédalier, etc.)
    //// SC Control Point(0x2A55) → Calibration / Réinitialisation
    public class CyclingSpeedAndCadenceService : BLEGattService
    {
        #region Public Fields

        public static Guid CharacteristicUuid = new Guid("00001816-0000-1000-8000-00805f9b34fb");

        #endregion

        #region Private Fields

        private IBLEGattCharacteristic _cscMeasurementharacteristic;

        #endregion

        #region Public Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="HeartRateService" /> class.
        /// </summary>
        /// <param name="devicePath">The device path.</param>
        public CyclingSpeedAndCadenceService(IService service)
            : base(service)
        {
        }

        #endregion

        #region Public Properties

        public IBLEGattCharacteristic CscMeasurementharacteristic => _cscMeasurementharacteristic;

        public override string Name => "Cycling Speed and Cadence";

        #endregion

        #region Public Methods

        /// <summary>
        /// Gets the pulse characteristic.
        /// </summary>
        /// <value>
        /// The pulse characteristic.
        /// </value>
        public async Task<byte[]> CscMeasurement()
        {
            if (_cscMeasurementharacteristic?.IsReadable == true)
            {
                return await _cscMeasurementharacteristic.GetValueAsync(true);
            }

            return null;
        }

        #endregion

        #region Protected Methods

        protected override async Task LoadCharacteristicsAsync()
        {
            await base.LoadCharacteristicsAsync();
            _cscMeasurementharacteristic = Characteristics?.SingleOrDefault(c => c.CharacteristicUuid.ShortUuid == (ushort)CharacteristicsNumbers.CSCMeasurement);
        }

        #endregion
    }
}
