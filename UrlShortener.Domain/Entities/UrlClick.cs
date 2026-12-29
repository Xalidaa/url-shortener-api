namespace UrlShortener.Domain.Entities
{
    public class UrlClick
    { 
        public Guid Id { get; set; }
        public Guid UrlId { get; set; }
        public DateTime ClickedAt { get; set; }
        public Url Url { get; set; } = null!;

    }
}
