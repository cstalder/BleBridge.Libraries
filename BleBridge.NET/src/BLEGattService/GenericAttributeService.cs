using System;
using System.Collections.Generic;
using System.Text;

namespace BleBridge.NET.BLEGattService
{
    public class GenericAttributeService : BLEGattService
    {
        public static Guid CharacteristicUuid = new Guid("00001801-0000-1000-8000-00805f9b34fb");
        public GenericAttributeService(IService service)
            : base(service)
        {
        }

        public override string Name => "Generic Attribute";
    }
}
