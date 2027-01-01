using Xunit;
using UrlShortener.Application.Validators;
namespace UrlShortener.Tests.Validators
{
    public class UrlValidatorTests
    {
        [Theory]
        [InlineData("https://example.com", true)]
        [InlineData("http://example.com", true)]
        [InlineData("ftp://example.com", false)]
        [InlineData("example.com", false)]
        [InlineData("", false)]
        public void IsValidUrl_WithDifferentUrls_ReturnsExpectedResult(string url, bool expected)
        { 

            // Act

            bool result = UrlValidator.IsValidUrl(url);

            // Assert

            Assert.Equal(expected, result);
        }

    }
}
