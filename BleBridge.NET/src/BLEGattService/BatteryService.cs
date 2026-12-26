using System;
using System.Collections.Generic;
using System.Text;

namespace BleBridge.NET.BLEGattService
{
    public class BatteryService : BLEGattService
    {
        public static Guid CharacteristicUuid = new Guid("0000180f-0000-1000-8000-00805f9b34fb");

        public BatteryService(IService service)
            : base(service)
        {
        }

        public override string Name => "Battery Service";

    }
}
