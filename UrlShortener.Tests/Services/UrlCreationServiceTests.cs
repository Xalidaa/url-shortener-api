using UrlShortener.Application.Exceptions;
using UrlShortener.Application.Interfaces;
using UrlShortener.Application.Services;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Tests.Services
{
    public class UrlCreationServiceTests
    {
        private class FakeUrlRepository : IUrlRepository
        {
            public int SaveChangesCallCount { get; private set; }

            public int CollisionsRemaining { get; set; }

            public Task<Url?> GetUrlAsync(string normalizedUrl)
            {
                return Task.FromResult<Url?>(null);
            }

            public Task CreateAsync(Url url)
            {
                return Task.CompletedTask;
            }

            public Task SaveChangesAsync()
            {
                SaveChangesCallCount++;

                if (CollisionsRemaining > 0)
                {
                    CollisionsRemaining--;
                    throw new ShortCodeAlreadyExistsException();
                }

                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task CreateShortUrlAsync_WhenCollisionOccurs_RetriesAndSucceeds()
        {
            // Arrange
            var repository = new FakeUrlRepository
            {
                CollisionsRemaining = 1
            };

            var service = new UrlCreationService(
                repository,
                "https://short.ly");

            // Act
            string result = await service.CreateShortUrlAsync(
                "https://example.com");

            // Assert
            Assert.StartsWith("https://short.ly/", result);
            Assert.Equal(2, repository.SaveChangesCallCount);
        }

        [Fact]
        public async Task CreateShortUrlAsync_WhenAllAttemptsCollide_ThrowsException()
        {
            // Arrange
            var repository = new FakeUrlRepository
            {
                CollisionsRemaining = 3
            };

            var service = new UrlCreationService(
                repository,
                "https://short.ly");

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CreateShortUrlAsync("https://example.com"));

            Assert.Equal(3, repository.SaveChangesCallCount);
        }
    }
}
