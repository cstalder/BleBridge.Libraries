using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BleBridge.NET.BLEGattService
{
    public interface IService
    {
        #region Public Properties

        Guid CharacteristicUuid { get; }

        #endregion

        #region Public Methods

        Task<IBLEGattCharacteristic> GetCharacteristicAsync(Guid serviceUuid);

        Task<List<IBLEGattCharacteristic>> GetCharacteristicsAsync();

        List<IBLEGattCharacteristic> GetCharacteristicsInternal();

        #endregion
    }
}
