using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using BleApi.NET;

namespace BleBridge.NET.BLEGattService
{
    public class BLEGattService : IDisposable
    {
        #region Protected Fields

        protected readonly IService _service;
        private readonly bool _canConnect;

        #endregion

        #region Internal Constructors

        internal BLEGattService(IService service, bool canConnect = false)
        {
            _service = service;
            Characteristics = new List<IBLEGattCharacteristic>();
            _canConnect = canConnect;
        }

        #endregion

        #region Public Properties

        public List<IBLEGattCharacteristic> Characteristics { get; }

        public Guid CharacteristicUuid => _service.CharacteristicUuid;

        public virtual string Name => "Generic Service";

        #endregion

        #region Public Methods

        public async Task<bool> ConnectAsync()
        {
            ////if(_canConnect)
            ////    _service.Connect();
            
            await LoadCharacteristicsAsync();

            return true;
        }

        public void Dispose()
        {
            foreach (var characteristic in Characteristics)
                characteristic.Dispose();

            Characteristics.Clear();
        }

        public IBLEGattCharacteristic GetCharacteristic(BTH_LE_UUID uuid)
        {
            foreach (IBLEGattCharacteristic characteristic2 in Characteristics)
            {
                if (characteristic2.CharacteristicUuid.Equal(uuid))
                {
                    return characteristic2;
                }
            }

            return null;
        }

        #endregion

        #region Protected Methods

        protected virtual async Task LoadCharacteristicsAsync()
        {
            Characteristics.Clear();
            try
            {
                var characteristics = await _service.GetCharacteristicsAsync();
                if (characteristics.Count == 0)
                {
                    Debug.WriteLine("        Pas de caractéristiques disponibles.");
                }

                foreach (IBLEGattCharacteristic characteristic in characteristics)
                {
                    Debug.WriteLine($"        Caractéristique: {characteristic.CharacteristicUuid} - {AllGattCharacteristics.lookup(characteristic.CharacteristicUuid)}");
                }

                Characteristics.AddRange(characteristics);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        #endregion
    }
}
