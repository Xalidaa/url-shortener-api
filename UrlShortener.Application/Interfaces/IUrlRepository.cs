using UrlShortener.Domain.Entities;

namespace UrlShortener.Application.Interfaces
{
    public interface IUrlRepository
    {
        Task<Url?> GetUrlAsync(string normalizedUrl);

        Task CreateAsync(Url url);

        Task SaveChangesAsync();
    }
}
