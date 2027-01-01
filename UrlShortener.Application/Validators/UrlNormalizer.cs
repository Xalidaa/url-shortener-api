namespace UrlShortener.Application.Validators
{
    public static class UrlNormalizer
    {
        public static string NormalizeUrl(string url)
        {
            Uri uri = new Uri(url); 
            UriBuilder uriBuilder = new UriBuilder(uri);

            uriBuilder.Scheme = uriBuilder.Scheme.ToLowerInvariant();
            uriBuilder.Host = uriBuilder.Host.ToLowerInvariant();

            if (uriBuilder.Port == 80 && uriBuilder.Scheme == Uri.UriSchemeHttp)
            {
                uriBuilder.Port = -1;
            }
            if (uriBuilder.Port == 443 && uriBuilder.Scheme == Uri.UriSchemeHttps)
            {
                uriBuilder.Port = -1;
            }

            if (string.IsNullOrEmpty(uriBuilder.Path))
            {
                uriBuilder.Path = "/";
            }

            return uriBuilder.ToString();
        }
    }
}
