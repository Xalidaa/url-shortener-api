namespace UrlShortener.Application.Validators
{
    public static class UrlValidator
    {
        public static bool IsValidUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }
            bool isWebUrl = Uri.TryCreate(url, UriKind.Absolute, out Uri? uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
            return isWebUrl;
        }

        
    }
}
