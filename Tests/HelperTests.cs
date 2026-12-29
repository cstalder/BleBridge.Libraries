using BleApi.NET;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class HelperTests
{
    [TestMethod]
    public void ReadsUnsignedLittleEndianValuesAndIgnoresTrailingBytes()
    {
        byte[] data = { 0x34, 0xFE, 0x56, 0x89, 0xFF };
        Assert.AreEqual((ushort)0xFE34, Helper.ShortFromBytes(data));
        Assert.AreEqual(0x8956FE34u, Helper.IntFromBytes(data));
    }

    [TestMethod]
    public void NullBuffersReturnZero()
    {
        Assert.AreEqual((ushort)0, Helper.ShortFromBytes(null));
        Assert.AreEqual(0u, Helper.IntFromBytes(null));
    }

    [TestMethod]
    public void IncompleteBuffersReturnZero()
    {
        Assert.AreEqual((ushort)0, Helper.ShortFromBytes(new byte[] { 1 }));
        Assert.AreEqual(0u, Helper.IntFromBytes(new byte[] { 1, 2, 3 }));
    }
}
