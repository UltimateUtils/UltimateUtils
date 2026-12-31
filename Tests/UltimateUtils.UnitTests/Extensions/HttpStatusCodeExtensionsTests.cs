using System.Net;
using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class HttpStatusCodeExtensionsTests
{
    [TestCase(HttpStatusCode.Continue, "15.2.1")]
    [TestCase(HttpStatusCode.OK, "15.3.1")]
    [TestCase(HttpStatusCode.PermanentRedirect, "15.4.9")]
    [TestCase(HttpStatusCode.NotFound, "15.5.5")]
    [TestCase(HttpStatusCode.MisdirectedRequest, "15.5.20")]
    [TestCase(HttpStatusCode.UpgradeRequired, "15.5.22")]
    [TestCase(HttpStatusCode.HttpVersionNotSupported, "15.6.6")]
    public void GetReferenceDocumentUrl_DefinedInRfc9110_ReturnsTheSection(HttpStatusCode statusCode, string section)
    {
        Assert.That(
            statusCode.GetReferenceDocumentUrl(),
            Is.EqualTo($"https://tools.ietf.org/html/rfc9110#section-{section}"));
    }

    [TestCase(HttpStatusCode.TooManyRequests)]
    [TestCase(HttpStatusCode.UnavailableForLegalReasons)]
    [TestCase(HttpStatusCode.InsufficientStorage)]
    [TestCase((HttpStatusCode)999)]
    public void GetReferenceDocumentUrl_NotDefinedInRfc9110_ReturnsNull(HttpStatusCode statusCode)
    {
        Assert.That(statusCode.GetReferenceDocumentUrl(), Is.Null);
    }
}
