using System.Text.Json;
using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class JsonExtensionsTests
{
    private static readonly Student _student =
        new("Ann", new Dictionary<string, int> { ["MathScore"] = 90 });

    [Test]
    public void Serialize_WithoutOptions_KeepsTheNames()
    {
        Assert.That(
            _student.Serialize(),
            Is.EqualTo("""{"FirstName":"Ann","Scores":{"MathScore":90}}"""));
    }

    [Test]
    public void Serialize_WithOptions_UsesTheOptions()
    {
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

        Assert.That(
            _student.Serialize(options),
            Is.EqualTo("""{"first_name":"Ann","scores":{"MathScore":90}}"""));
    }

    [Test]
    public void Serialize_Null_ReturnsNullLiteral()
    {
        Assert.That(((Student?)null).Serialize(), Is.EqualTo("null"));
    }

    [Test]
    public void SerializeWithCamelCaseKey_ConvertsPropertyNamesAndDictionaryKeys()
    {
        Assert.That(
            _student.SerializeWithCamelCaseKey(),
            Is.EqualTo("""{"firstName":"Ann","scores":{"mathScore":90}}"""));
    }

    [Test]
    public void SerializeWithCamelCaseKey_WithoutDictionaryKeys_ConvertsOnlyPropertyNames()
    {
        Assert.That(
            _student.SerializeWithCamelCaseKey(convertDictionaryKeys: false),
            Is.EqualTo("""{"firstName":"Ann","scores":{"MathScore":90}}"""));
    }

    [TestCase(true, "mathScore")]
    [TestCase(false, "MathScore")]
    public void SerializeWithCamelCaseKey_Indented(bool convertDictionaryKeys, string expectedKey)
    {
        string expected =
            $$"""
              {
                "firstName": "Ann",
                "scores": {
                  "{{expectedKey}}": 90
                }
              }
              """;

        Assert.That(
            _student.SerializeWithCamelCaseKey(indented: true, convertDictionaryKeys),
            Is.EqualTo(expected.ReplaceLineEndings()));
    }

    private sealed record Student(string FirstName, Dictionary<string, int> Scores);
}
