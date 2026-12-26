namespace BleBridge.NET.BLEGattService
{
    public enum KETTLERSecuredCommands
    {
        EnableWriteOperations = 1,
        DisableWriteOperations = 2,
        ResetTheDisplayValue = 3,
        ResetTheDisplaySoftwareOrReboot = 5,
        EnableDisplay = 6,
        DisableDisplay = 7,
        DisplaySegmentTest = 8,
        LockButtons = 9,
        EnableTransferButtons = 10,
        ResetBLEConnectionAndModule = 11
    }
}
