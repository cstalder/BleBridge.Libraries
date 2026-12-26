using System;

namespace BleApi.NET
{
    public interface IDeviceProperty
    {
        #region Public Properties

        DevicePropertyKey? Key { get; set; }

        DevicePropertyType Type { get; set; }

        bool ValueBool { get; set; }

        byte ValueByte { get; set; }

        Guid ValueGuid { get; set; }

        string ValueString { get; set; }

        #endregion
    }
}