using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class GenericObjectExtensionsTests
{
    [Test]
    public void EnsureNotNull_NotNull_DoesNotThrow()
    {
        string? text = "a";
        int? number = 1;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => text.EnsureNotNull(), Throws.Nothing);
            Assert.That(() => number.EnsureNotNull(), Throws.Nothing);
        }
    }

    [Test]
    public void EnsuringNotNull_NotNull_ReturnsTheArgument()
    {
        object? instance = new();
        int? number = 1;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(instance.EnsuringNotNull(), Is.SameAs(instance));
            Assert.That(number.EnsuringNotNull(), Is.EqualTo(1));
        }
    }

    [Test]
    public void EnsureNotNull_EnsuringNotNull_Null_ThrowWithTheCallersExpression()
    {
        string? text = null;
        int? number = null;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => text.EnsureNotNull(), _ThrowsFor("text"));
            Assert.That(() => number.EnsureNotNull(), _ThrowsFor("number"));
            Assert.That(() => text.EnsuringNotNull(), _ThrowsFor("text"));
            Assert.That(() => number.EnsuringNotNull(), _ThrowsFor("number"));
        }
    }

    [Test]
    public void EnsureNotNull_EnsuringNotNull_Null_ThrowWithTheGivenParamName()
    {
        string? text = null;
        int? number = null;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => text.EnsureNotNull("custom"), _ThrowsFor("custom"));
            Assert.That(() => number.EnsureNotNull("custom"), _ThrowsFor("custom"));
            Assert.That(() => text.EnsuringNotNull("custom"), _ThrowsFor("custom"));
            Assert.That(() => number.EnsuringNotNull("custom"), _ThrowsFor("custom"));
        }
    }

    [Test]
    public void IsNull_IsNotNull()
    {
        string? nullText = null;
        string? text = "";
        int? nullNumber = null;
        int? number = 0;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(nullText.IsNull(), Is.True);
            Assert.That(nullText.IsNotNull(), Is.False);
            Assert.That(text.IsNull(), Is.False);
            Assert.That(text.IsNotNull(), Is.True);

            Assert.That(nullNumber.IsNull(), Is.True);
            Assert.That(nullNumber.IsNotNull(), Is.False);
            Assert.That(number.IsNull(), Is.False);
            Assert.That(number.IsNotNull(), Is.True);
        }
    }

    private static NUnit.Framework.Constraints.IResolveConstraint _ThrowsFor(string paramName)
    {
        return
            Throws
                .ArgumentNullException
                .With
                .Property(nameof(ArgumentNullException.ParamName))
                .EqualTo(paramName);
    }
}
