using System;
using BleBridge.NET.BLECharacteristic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class CyclingTests
{
    [TestMethod]
    public void CscReadsWheelAndCrankAfterOneFlagByte()
    {
        byte[] packet = { 3, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        Assert.IsTrue(CscMeasurementParser.TryParse(packet, out var value));
        Assert.AreEqual(0x04030201u, value.CumulativeWheelRevolutions);
        Assert.AreEqual((ushort)0x0605, value.LastWheelEventTime);
        Assert.AreEqual((ushort)0x0807, value.CumulativeCrankRevolutions);
        Assert.AreEqual((ushort)0x0a09, value.LastCrankEventTime);
    }

    [TestMethod]
    [DataRow(1, 7)]
    [DataRow(2, 5)]
    [DataRow(3, 11)]
    public void CscRejectsEveryTruncatedPrefix(int flags, int length)
    {
        var packet = new byte[length];
        packet[0] = (byte)flags;
        for (int i = 0; i < length; i++)
        {
            Assert.IsFalse(CscMeasurementParser.TryParse(packet[..i], out var result));
            Assert.IsNull(result);
        }
    }

    [TestMethod]
    public void PowerReferenceFlagsDoNotAddFields()
    {
        var value = CyclingPowerMeasurementParser.Parse(new byte[] { 15, 0, 255, 255, 80, 2, 1 });
        Assert.AreEqual((short)-1, value.InstantaneousPower);
        Assert.AreEqual((byte)80, value.PedalPowerBalance);
        Assert.AreEqual((ushort)258, value.AccumulatedTorque);
    }

    [TestMethod]
    public void PowerReadsEnergyAfterForceAndAngles()
    {
        byte[] packet = { 0x40, 0x0f, 100, 0, 10, 0, 254, 255, 1, 2, 3, 4, 5, 6, 7, 42, 0 };
        var value = CyclingPowerMeasurementParser.Parse(packet);
        Assert.AreEqual((short)10, value.ExtremeForceMax);
        Assert.AreEqual((short)-2, value.ExtremeForceMin);
        Assert.AreEqual((ushort)42, value.AccumulatedEnergy);
    }
}
