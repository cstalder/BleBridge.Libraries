using System;
using System.Collections.Generic;
using System.Text;

namespace BleBridge.NET.BLEGattService
{
    public class GenericAccessService : BLEGattService
    {
        public static Guid CharacteristicUuid = new Guid("00001800-0000-1000-8000-00805f9b34fb");
        public GenericAccessService(IService service)
            : base(service)
        {
        }

        public override string Name => "Generic Access";
    }
}
