using System;
using System.Collections.Generic;
using BleApi.NET;

namespace BleBridge.NET
{
    public class AllGattDescriptors
    {
        #region Private Fields

        private static readonly IDictionary<Guid, String> attributes = new Dictionary<Guid, String>();

        #endregion

        #region Static Constructor

        static AllGattDescriptors()
        {
            attributes.Add(new Guid("00002900-0000-1000-8000-00805f9b34fb"), "Characteristic Extended Properties");
            attributes.Add(new Guid("00002901-0000-1000-8000-00805f9b34fb"), "Characteristic User Description");
            attributes.Add(new Guid("00002902-0000-1000-8000-00805f9b34fb"), "Client Characteristic Configuration");
            attributes.Add(new Guid("00002903-0000-1000-8000-00805f9b34fb"), "Server Characteristic Configuration");
            attributes.Add(new Guid("00002904-0000-1000-8000-00805f9b34fb"), "Characteristic Presentation Format");
            attributes.Add(new Guid("00002905-0000-1000-8000-00805f9b34fb"), "Characteristic Aggregate Format");
            attributes.Add(new Guid("00002906-0000-1000-8000-00805f9b34fb"), "Valid Range");
            attributes.Add(new Guid("00002907-0000-1000-8000-00805f9b34fb"), "External Report Reference");
            attributes.Add(new Guid("00002908-0000-1000-8000-00805f9b34fb"), "Report Reference");
            attributes.Add(new Guid("00002909-0000-1000-8000-00805f9b34fb"), "Number of Digitals");
            attributes.Add(new Guid("0000290a-0000-1000-8000-00805f9b34fb"), "Value Trigger Setting");
            attributes.Add(new Guid("0000290b-0000-1000-8000-00805f9b34fb"), "Environmental Sensing Configuration");
            attributes.Add(new Guid("0000290c-0000-1000-8000-00805f9b34fb"), "Environmental Sensing Measurement");
            attributes.Add(new Guid("0000290d-0000-1000-8000-00805f9b34fb"), "Environmental Sensing Trigger Setting");
            attributes.Add(new Guid("0000290e-0000-1000-8000-00805f9b34fb"), "Time Trigger Setting");
        }

        #endregion

        #region Public Static Methods

        public static string lookup(Guid uuid)
        {
            return lookup(uuid, $"AllGattDescriptors -->{uuid}");
        }

        public static string lookup(BTH_LE_UUID uuid)
        {
            if (uuid.IsShortUuid == 1)
            {
                var uuidLong = Guid.Parse($"{{0000{uuid.ShortUuid:x4}-0000-1000-8000-00805f9b34fb}}");
                return lookup(uuidLong);
            }
            else
                return lookup(uuid.LongUuid);
        }

        public static string lookup(Guid uuid, string defaultName)
        {
            attributes.TryGetValue(uuid, out string name);
            return name == null ? defaultName : name;
        }

        #endregion
    }
}
