using Microsoft.EntityFrameworkCore;
using Npgsql;
using UrlShortener.Application.Exceptions;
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
            return await _context.Urls
                .FirstOrDefaultAsync(u => u.NormalizedUrl == normalizedUrl);
        }

        public async Task SaveChangesAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException postgresEx
                      && postgresEx.SqlState == PostgresErrorCodes.UniqueViolation
                      && postgresEx.ConstraintName == "IX_Urls_ShortCode")
            {
                foreach (var entry in _context.ChangeTracker.Entries<Url>()
                             .Where(e => e.State == EntityState.Added))
                {
                    entry.State = EntityState.Detached;
                }

                throw new ShortCodeAlreadyExistsException();
            }
        }
    }
}