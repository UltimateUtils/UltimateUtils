using System.Net;
using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class EnumExtensionsTests
{
    #region ToEnum

    [Test]
    public void ToEnum_Name_ReturnsTheMember()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("Monday".ToEnum<DayOfWeek>(), Is.EqualTo(DayOfWeek.Monday));
            Assert.That("monday".ToEnum<DayOfWeek>(ignoreCase: true), Is.EqualTo(DayOfWeek.Monday));
        }
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("monday")]
    [TestCase("Someday")]
    [TestCase("1")]
    [TestCase("999")]
    [TestCase("Monday,Tuesday")]
    public void ToEnum_NotAName_ThrowsArgumentException(string? text)
    {
        Assert.That(() => text!.ToEnum<DayOfWeek>(), Throws.ArgumentException);
    }

    [Test]
    public void ToEnum_IgnoreCase_PrefersTheExactMatch()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("Foo".ToEnum<CaseVariants>(ignoreCase: true), Is.EqualTo(CaseVariants.Foo));
            Assert.That("foo".ToEnum<CaseVariants>(ignoreCase: true), Is.EqualTo(CaseVariants.foo));
        }
    }

    [Test]
    public void ToEnum_Flags_AcceptsCommaSeparatedNames()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("Read, Execute".ToEnum<Access>(), Is.EqualTo(Access.Read | Access.Execute));
            Assert.That("read,execute".ToEnum<Access>(ignoreCase: true), Is.EqualTo(Access.Read | Access.Execute));
            Assert.That(() => "Read, 4".ToEnum<Access>(), Throws.ArgumentException);
            Assert.That(() => "Read,".ToEnum<Access>(), Throws.ArgumentException);
        }
    }

    #endregion

    #region ConvertEnum

    [Test]
    public void ConvertEnum_MatchesByNameNotByValue()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Source.X.ConvertEnum<Source, Target>(), Is.EqualTo(Target.X));
            Assert.That(Source.Y.ConvertEnum<Source, Target>(), Is.EqualTo(Target.Y));
        }
    }

    [Test]
    public void ConvertEnum_IgnoreCase()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => Source.Mixed.ConvertEnum<Source, Target>(), Throws.ArgumentException);
            Assert.That(Source.Mixed.ConvertEnum<Source, Target>(ignoreCase: true), Is.EqualTo(Target.MIXED));
        }
    }

    [Test]
    public void ConvertEnum_NoMatchingName_ThrowsArgumentException()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => Source.OnlyInSource.ConvertEnum<Source, Target>(), Throws.ArgumentException);

            // Undefined in Source, though Target has a member with the value 5.
            Assert.That(() => ((Source)5).ConvertEnum<Source, Target>(), Throws.ArgumentException);
        }
    }

    [Test]
    public void ConvertEnum_Nullable()
    {
        Source? value = Source.X;
        Source? nullValue = null;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(value.ConvertEnum<Source, Target>(), Is.EqualTo(Target.X));
            Assert.That(nullValue.ConvertEnum<Source, Target>(), Is.Null);
        }
    }

    [Test]
    public void ConvertEnum_Aliases_TriesAllNames()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(
                HttpStatusCode.Redirect.ConvertEnum<HttpStatusCode, WithRedirect>(),
                Is.EqualTo(WithRedirect.Redirect));
            Assert.That(
                HttpStatusCode.Redirect.ConvertEnum<HttpStatusCode, WithFound>(),
                Is.EqualTo(WithFound.Found));
        }
    }

    [Test]
    public void ConvertEnum_AliasesMatchDifferentValues_ThrowsArgumentException()
    {
        Assert.That(
            () => HttpStatusCode.Redirect.ConvertEnum<HttpStatusCode, WithRedirectAndFound>(),
            Throws.ArgumentException);
    }

    [Test]
    public void ConvertEnum_Flags_ConvertsMemberByMember()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(
                (Access.Read | Access.Execute).ConvertEnum<Access, Permission>(),
                Is.EqualTo(Permission.Read | Permission.Execute));

            // Permission has no ReadWrite.
            Assert.That(
                Access.ReadWrite.ConvertEnum<Access, Permission>(),
                Is.EqualTo(Permission.Read | Permission.Write));
        }
    }

    [Test]
    public void ConvertEnum_Flags_Zero_ReturnsZero()
    {
        using (Assert.EnterMultipleScope())
        {
            // The zero members have different names.
            Assert.That(Access.None.ConvertEnum<Access, Permission>(), Is.EqualTo(Permission.Nothing));

            // Overlapping has no zero member.
            Assert.That(default(Overlapping).ConvertEnum<Overlapping, Permission>(), Is.EqualTo(Permission.Nothing));
        }
    }

    [Test]
    public void ConvertEnum_Flags_NotFullyConvertible_ThrowsArgumentException()
    {
        using (Assert.EnterMultipleScope())
        {
            // Permission has no Delete.
            Assert.That(
                () => (Access.Read | Access.Delete).ConvertEnum<Access, Permission>(),
                Throws.ArgumentException);

            // 64 is undefined.
            Assert.That(
                () => (Access.Read | (Access)64).ConvertEnum<Access, Permission>(),
                Throws.ArgumentException);
        }
    }

    [Test]
    public void ConvertEnum_Flags_MembersShareBits()
    {
        // ToString() gives "7" for this value.
        Assert.That(
            (Overlapping.Ab | Overlapping.Bc).ConvertEnum<Overlapping, OverlappingTarget>(),
            Is.EqualTo(OverlappingTarget.Ab | OverlappingTarget.Bc));
    }

    [Test]
    public void ConvertEnum_Flags_PrefersCombinedMembersToTheirParts()
    {
        // CombinedTarget has no All, but its ReadWrite is not Read | Write.
        Assert.That(
            Combined.All.ConvertEnum<Combined, CombinedTarget>(),
            Is.EqualTo(CombinedTarget.ReadWrite | CombinedTarget.Execute));
    }

    [Test]
    public void ConvertEnum_Flags_HighestBit()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(
                UnsignedBits.Both.ConvertEnum<UnsignedBits, SmallBits>(),
                Is.EqualTo(SmallBits.Low | SmallBits.High));
            Assert.That(
                SignedBits.Both.ConvertEnum<SignedBits, SmallBits>(),
                Is.EqualTo(SmallBits.Low | SmallBits.High));
        }
    }

    [Test]
    public void ConvertEnum_FlagsToNonFlags_ConvertsOnlySingleMembers()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Access.Read.ConvertEnum<Access, NonFlagsAccess>(), Is.EqualTo(NonFlagsAccess.Read));
            Assert.That(
                () => Access.ReadWrite.ConvertEnum<Access, NonFlagsAccess>(),
                Throws.ArgumentException);
            Assert.That(
                () => Access.None.ConvertEnum<Access, NonFlagsAccess>(),
                Throws.ArgumentException);
        }
    }

    #endregion

    #region Enums

    private enum CaseVariants
    {
        Foo = 1,
        foo = 2,
    }

    private enum Source
    {
        X,
        Y,
        Mixed,
        OnlyInSource,
    }

    private enum Target
    {
        Y,
        X,
        MIXED,
        OnlyInTarget = 5,
    }

    private enum WithRedirect
    {
        Redirect = 1,
    }

    private enum WithFound
    {
        Found = 1,
    }

    private enum WithRedirectAndFound
    {
        Redirect = 1,
        Found = 2,
    }

    [Flags]
    private enum Access
    {
        None = 0,
        Read = 1,
        Write = 2,
        ReadWrite = Read | Write,
        Execute = 4,
        Delete = 8,
    }

    [Flags]
    private enum Permission
    {
        Nothing = 0,
        Execute = 1,
        Write = 2,
        Read = 4,
    }

    private enum NonFlagsAccess
    {
        Read = 1,
        Write = 2,
    }

    [Flags]
    private enum Overlapping
    {
        Ab = 3,
        Bc = 6,
    }

    [Flags]
    private enum OverlappingTarget
    {
        Ab = 1,
        Bc = 2,
    }

    [Flags]
    private enum Combined
    {
        Read = 1,
        Write = 2,
        ReadWrite = Read | Write,
        Execute = 4,
        All = ReadWrite | Execute,
    }

    [Flags]
    private enum CombinedTarget
    {
        Read = 1,
        Write = 2,
        Execute = 4,
        ReadWrite = 8,
    }

    [Flags]
    private enum UnsignedBits : ulong
    {
        Low = 1,
        High = 1UL << 63,
        Both = Low | High,
    }

    [Flags]
    private enum SignedBits
    {
        Low = 1,
        High = int.MinValue,
        Both = Low | High,
    }

    [Flags]
    private enum SmallBits : byte
    {
        Low = 1,
        High = 2,
    }

    #endregion
}
