using Xunit;
using UrlShortener.Application.Validators;

namespace UrlShortener.Tests.Validators
{
    public class UrlNormalizerTests
    {
        [Theory]
        [InlineData("HTTPS://Example.COM", "https://example.com/")]
        [InlineData("http://Example.com:80", "http://example.com/")]
        [InlineData("https://Example.com:443/products", "https://example.com/products")]
        [InlineData("https://Example.com:8080", "https://example.com:8080/")]
        [InlineData("HTTPS://Example.COM/products?id=10#details", "https://example.com/products?id=10#details")]

        public void NormalizeUrl_WithDifferentUrls_ReturnsNormalizedUrl(string inputUrl, string expected)
        {
            string result = UrlNormalizer.NormalizeUrl(inputUrl);
            Assert.Equal(expected, result);
        }
    }
}
