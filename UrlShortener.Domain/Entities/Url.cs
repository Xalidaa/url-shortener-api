namespace UrlShortener.Domain.Entities
{
    public class Url
    {
        public Guid Id { get; set; }
        public string OriginalUrl { get; set; } = string.Empty;
        public string NormalizedUrl { get; set; } = string.Empty;
        public string ShortCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public ICollection<UrlClick> Clicks { get; set; } = new List<UrlClick>();
    }
}
