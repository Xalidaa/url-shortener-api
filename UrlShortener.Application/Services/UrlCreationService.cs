using UrlShortener.Application.Interfaces;
using UrlShortener.Application.Validators;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Application.Services
{
    public class UrlCreationService
    {
        private readonly IUrlRepository _urlRepository;
        private readonly string _baseUrl;

        public UrlCreationService(IUrlRepository urlRepository, string baseUrl)
        {
            _urlRepository = urlRepository;
            _baseUrl = baseUrl;
        }

        public async Task<string> CreateShortUrlAsync(string originalUrl)
        {
            bool isValid = UrlValidator.IsValidUrl(originalUrl);
            if (!isValid)
            {
                throw new ArgumentException("Invalid URL format.", nameof(originalUrl));
            }

            string normalizedUrl = UrlNormalizer.NormalizeUrl(originalUrl);

            var exists = await _urlRepository.GetUrlAsync(normalizedUrl);
            if(exists != null)
            {
                return $"{_baseUrl}/{exists.ShortCode}";
            }

            string shortCode = ShortCodeGenerator.GenerateShortCode();

            Url result = new Url
            {
                OriginalUrl = originalUrl,
                NormalizedUrl = normalizedUrl,
                ShortCode = shortCode,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddYears(5)
            };

            await _urlRepository.CreateAsync(result);
            await _urlRepository.SaveChangesAsync();
            return $"{_baseUrl}/{shortCode}";
        }
    }
}
