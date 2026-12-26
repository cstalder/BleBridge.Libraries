namespace BleApi.Discover.net.DataContracts
{
    public class BthDeviceInfo
    {
        #region Public Properties

        /// <summary>
        /// Gets or sets the class unique identifier.
        /// </summary>
        /// <value>
        /// The class unique identifier.
        /// </value>
        public string ClassGUID { get; set; }

        /// <summary>
        /// Gets or sets the device instance identifier.
        /// </summary>
        /// <value>
        /// The device instance identifier.
        /// </value>
        public string DeviceInstanceId { get; set; }

        /// <summary>
        /// Gets or sets the hardware identifier.
        /// </summary>
        /// <value>
        /// The hardware identifier.
        /// </value>
        public string HardwareId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets the name of the property class.
        /// </summary>
        /// <value>
        /// The name of the property class.
        /// </value>
        public string PropertyClassName { get; internal set; }

        #endregion
    }
}
