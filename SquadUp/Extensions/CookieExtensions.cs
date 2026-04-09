namespace SquadUp.Extensions
{
    public static class CookieExtensions
    {
        public static void AppendAuthCookie(this HttpResponse response, string token)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddDays(7),
                SameSite = SameSiteMode.Strict,
                Secure = false,
                Path = "/"
            };

            response.Cookies.Append("squadup_auth", token, cookieOptions);
        }
    }
}
