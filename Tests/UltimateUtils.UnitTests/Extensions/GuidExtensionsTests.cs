using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class GuidExtensionsTests
{
    [TestCase("0f8fad5b-d9cb-469f-a165-70867728950e")]
    [TestCase("0F8FAD5BD9CB469FA16570867728950E")]
    [TestCase("{0f8fad5b-d9cb-469f-a165-70867728950e}")]
    public void ToGuid_ValidText_ReturnsTheGuid(string text)
    {
        var expected =
            new Guid(0x0f8fad5b, 0xd9cb, 0x469f, 0xa1, 0x65, 0x70, 0x86, 0x77, 0x28, 0x95, 0x0e);

        Assert.That(text.ToGuid(), Is.EqualTo(expected));
    }

    [TestCase("")]
    [TestCase("not-a-guid")]
    public void ToGuid_InvalidText_ThrowsFormatException(string text)
    {
        Assert.That(() => text.ToGuid(), Throws.TypeOf<FormatException>());
    }

    [Test]
    public void ToGuid_Null_ThrowsArgumentNullException()
    {
        string text = null!;

        Assert.That(() => text.ToGuid(), Throws.ArgumentNullException);
    }
}
