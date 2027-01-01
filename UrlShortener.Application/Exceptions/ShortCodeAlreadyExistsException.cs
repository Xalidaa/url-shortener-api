namespace UrlShortener.Application.Exceptions
{
    public class ShortCodeAlreadyExistsException : Exception
    {
        public ShortCodeAlreadyExistsException() : base("The generated short code already exists.")
        {
        }
    }
}
