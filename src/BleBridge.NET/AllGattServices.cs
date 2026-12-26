using System;
using System.Collections.Generic;
using BleApi.NET;

namespace BleBridge.NET
{
    public class AllGattServices
    {
        #region Public Fields

        public static Guid BatteryService = new Guid("0000180f-0000-1000-8000-00805f9b34fb");
        public static Guid DeviceInformation = new Guid("0000180a-0000-1000-8000-00805f9b34fb");
        public static Guid HEART_RATE_MEASUREMENT = new Guid("00002a37-0000-1000-8000-00805f9b34fb");
        public static Guid HeartRate = new Guid("0000180d-0000-1000-8000-00805f9b34fb");

        #endregion

        #region Private Fields

        private static readonly IDictionary<Guid, String> attributes = new Dictionary<Guid, String>();

        #endregion

        #region Static Constructor

        static AllGattServices()
        {
            attributes.Add(new Guid("00001800-0000-1000-8000-00805f9b34fb"), "Generic Access");
            attributes.Add(new Guid("00001801-0000-1000-8000-00805f9b34fb"), "Generic Attribute");
            attributes.Add(new Guid("00001802-0000-1000-8000-00805f9b34fb"), "Immediate Alert");
            attributes.Add(new Guid("00001803-0000-1000-8000-00805f9b34fb"), "Link Loss");
            attributes.Add(new Guid("00001804-0000-1000-8000-00805f9b34fb"), "Tx Power");
            attributes.Add(new Guid("00001805-0000-1000-8000-00805f9b34fb"), "Current Time Service");
            attributes.Add(new Guid("00001806-0000-1000-8000-00805f9b34fb"), "Reference Time Update Service");
            attributes.Add(new Guid("00001807-0000-1000-8000-00805f9b34fb"), "Next DST Change Service");
            attributes.Add(new Guid("00001808-0000-1000-8000-00805f9b34fb"), "Glucose");
            attributes.Add(new Guid("00001809-0000-1000-8000-00805f9b34fb"), "Health Thermometer");
            attributes.Add(DeviceInformation, "Device Information");
            attributes.Add(HeartRate, "Heart Rate");
            attributes.Add(new Guid("0000180e-0000-1000-8000-00805f9b34fb"), "Phone Alert Status Service");
            attributes.Add(BatteryService, "Battery Service");
            attributes.Add(new Guid("00001810-0000-1000-8000-00805f9b34fb"), "Blood Pressure");
            attributes.Add(new Guid("00001811-0000-1000-8000-00805f9b34fb"), "Alert Notification Service");
            attributes.Add(new Guid("00001812-0000-1000-8000-00805f9b34fb"), "Human Interface Device");
            attributes.Add(new Guid("00001813-0000-1000-8000-00805f9b34fb"), "Scan Parameters");
            attributes.Add(new Guid("00001814-0000-1000-8000-00805f9b34fb"), "Running Speed and Cadence");
            attributes.Add(new Guid("00001815-0000-1000-8000-00805f9b34fb"), "Automation IO");
            attributes.Add(new Guid("00001816-0000-1000-8000-00805f9b34fb"), "Cycling Speed and Cadence");
            attributes.Add(new Guid("00001818-0000-1000-8000-00805f9b34fb"), "Cycling Power");
            attributes.Add(new Guid("00001819-0000-1000-8000-00805f9b34fb"), "Location and Navigation");
            attributes.Add(new Guid("0000181a-0000-1000-8000-00805f9b34fb"), "Environmental Sensing");
            attributes.Add(new Guid("0000181b-0000-1000-8000-00805f9b34fb"), "Body Composition");
            attributes.Add(new Guid("0000181c-0000-1000-8000-00805f9b34fb"), "User Data");
            attributes.Add(new Guid("0000181d-0000-1000-8000-00805f9b34fb"), "Weight Scale");
            attributes.Add(new Guid("0000181e-0000-1000-8000-00805f9b34fb"), "Bond Management Service");
            attributes.Add(new Guid("0000181f-0000-1000-8000-00805f9b34fb"), "Continuous Glucose Monitoring");
            attributes.Add(new Guid("00001820-0000-1000-8000-00805f9b34fb"), "Internet Protocol Support Service");
            attributes.Add(new Guid("00001821-0000-1000-8000-00805f9b34fb"), "Indoor Positioning");
            attributes.Add(new Guid("00001822-0000-1000-8000-00805f9b34fb"), "Pulse Oximeter Service");
            attributes.Add(new Guid("00001823-0000-1000-8000-00805f9b34fb"), "HTTP Proxy");
            attributes.Add(new Guid("00001824-0000-1000-8000-00805f9b34fb"), "Transport Discovery");
            attributes.Add(new Guid("00001825-0000-1000-8000-00805f9b34fb"), "Object Transfer Service");
            attributes.Add(new Guid("00001826-0000-1000-8000-00805f9b34fb"), "Fitness Machine");
            attributes.Add(new Guid("00001827-0000-1000-8000-00805f9b34fb"), "Mesh Provisioning Service");
            attributes.Add(new Guid("00001828-0000-1000-8000-00805f9b34fb"), "Mesh Proxy Service");
            attributes.Add(new Guid("00001829-0000-1000-8000-00805f9b34fb"), "Reconnection Configuration");

            // Sample Characteristics.
            attributes.Add(HEART_RATE_MEASUREMENT, "Heart Rate Measurement");
            attributes.Add(new Guid("00002a29-0000-1000-8000-00805f9b34fb"), "Manufacturer Name String");

            attributes.Add(new Guid("00002a00-0000-1000-8000-00805f9b34fb"), "Device Name");
            attributes.Add(new Guid("00002a01-0000-1000-8000-00805f9b34fb"), "Appearance");
            attributes.Add(new Guid("00002a02-0000-1000-8000-00805f9b34fb"), "Peripheral Privacy Flag");
            attributes.Add(new Guid("00002a03-0000-1000-8000-00805f9b34fb"), "Reconnection Address");
            attributes.Add(new Guid("00002a04-0000-1000-8000-00805f9b34fb"), "Manufacturer Name String");
            attributes.Add(new Guid("00002a05-0000-1000-8000-00805f9b34fb"), "Service Changed");
            attributes.Add(new Guid("00002A06-0000-1000-8000-00805f9b34fb"), "Alert level");
        }

        #endregion

        #region Public Static Methods

        public static string lookup(Guid uuid)
        {
            return lookup(uuid, $"AllGattServices -->{uuid}");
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
