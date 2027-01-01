using Microsoft.EntityFrameworkCore;
using UrlShortener.Application.Interfaces;
using UrlShortener.Domain.Entities;
using UrlShortener.Infrastructure.Data;

namespace UrlShortener.Infrastructure.Repositories
{
    public class UrlRepository : IUrlRepository
    {
        private readonly UrlShortenerDbContext _context;

        public UrlRepository(UrlShortenerDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Url url)
        {
            await _context.Urls.AddAsync(url);
        }

        public async Task<Url?> GetUrlAsync(string normalizedUrl)
        {
            var url = await _context.Urls.FirstOrDefaultAsync(u => u.NormalizedUrl == normalizedUrl);
            return url;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
