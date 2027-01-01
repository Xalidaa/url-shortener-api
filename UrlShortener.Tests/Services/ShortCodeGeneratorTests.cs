using Xunit;
using UrlShortener.Application.Services;
namespace UrlShortener.Tests.Services
{
    public class ShortCodeGeneratorTests
    {
        [Fact]
        public void GenerateShortCode_ReturnsSixCharacters()
        {
            string result = ShortCodeGenerator.GenerateShortCode();
            Assert.Equal(6, result.Length);
        }

        [Fact]
        public void GenerateShortCode_ContainsOnlyBase62Characters()
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            string result = ShortCodeGenerator.GenerateShortCode();

            Assert.All(result, character => Assert.Contains(character, chars));
        }
    }
}
