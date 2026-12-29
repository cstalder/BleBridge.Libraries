using System;
using BleBridge.NET.BLEGattService;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class HeartRateTests
{
    [TestMethod]
    [DataRow("0648", 72)]
    [DataRow("012C01", 300)]
    [DataRow("08781000", 120)]
    public void PulseUsesFormatBitAndLittleEndian(string hex, int expected)
    {
        Assert.AreEqual((short)expected, HeartRateService.ParsePulse(Convert.FromHexString(hex)));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("00")]
    [DataRow("0148")]
    public void RejectsIncompletePulse(string hex)
    {
        Assert.ThrowsException<FormatException>(() => HeartRateService.ParsePulse(Convert.FromHexString(hex)));
    }

    [TestMethod]
    public void ChestLocationIsOneByte()
    {
        Assert.AreEqual((short)1, HeartRateService.ParseSensorLocation(new byte[] { 1 }));
    }

    [TestMethod]
    public void RejectsEmptyLocation()
    {
        Assert.ThrowsException<FormatException>(() => HeartRateService.ParseSensorLocation(Array.Empty<byte>()));
    }
}
