using System.Security.Cryptography;

namespace UrlShortener.Application.Services
{
    public  static class ShortCodeGenerator
    {
        public static string GenerateShortCode()
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            int i = 0;
            string shortCode = "";
            while (i < 6)
            {
                int randomNum = RandomNumberGenerator.GetInt32(0, 62);
                shortCode += chars[randomNum];
                i++;
            }

            return shortCode;
        }

        

    }
}
