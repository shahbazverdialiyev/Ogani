using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.DTOs.Auth;
using System.Security.Claims;

namespace Ogani.WebApp.UI.Extensions
{
    public static class WebUiAuthenticationExtensions
    {
        private const string SecurityStampClaim = "SecurityStampClaim";
        private const string VersionClaim = "VersionClaim";

        public static IServiceCollection AddCookieAuthentication(
            this IServiceCollection services)
        {
            services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "Ogani.Auth.Cookie";
                    options.LoginPath = "/Account/Login";
                    options.LogoutPath = "/Account/Logout";
                    options.AccessDeniedPath = "/Errors/403";

                    options.Cookie.HttpOnly = true;
                    options.Events.OnValidatePrincipal = ValidatePrincipalAsync;
                });

            return services;
        }

        public static async Task SignInUserAsync(this HttpContext httpContext, AppUserDTO userDto, bool isPersistent = false)
        {
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = isPersistent,
                ExpiresUtc = isPersistent
                    ? DateTimeOffset.UtcNow.AddDays(7)
                    : DateTimeOffset.UtcNow.AddHours(2)
            };

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                CreatePrincipal(userDto),
                authProperties
                );
        }

        public static async Task SignOutUserAsync(this HttpContext httpContext)
        {
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        private static async Task ValidatePrincipalAsync(CookieValidatePrincipalContext ctx)
        {
            var userId = ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var cookieSecurity = ctx.Principal?.FindFirstValue(SecurityStampClaim);
            var cookieVersion = ctx.Principal?.FindFirstValue(VersionClaim);

            var authService = ctx.HttpContext.RequestServices.GetRequiredService<IAuthService>();
            var user = userId is null ? null : await authService.GetUserByIdAsync(userId);

            if (user is null || user.SecurityStamp != cookieSecurity)
            {
                ctx.RejectPrincipal();
                await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return;
            }

            if (user.ConcurrencyStamp != cookieVersion)
            {
                var identity = new ClaimsIdentity(CreatePrincipal(user).Claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);
                ctx.ReplacePrincipal(new ClaimsPrincipal(identity));
                ctx.ShouldRenew = true;
            }
        }

        private static ClaimsPrincipal CreatePrincipal(AppUserDTO userDto)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userDto.Id),
                new Claim(ClaimTypes.Name, userDto.UserName),
                new Claim(ClaimTypes.GivenName, userDto.FirstName),
                new Claim(ClaimTypes.Surname, userDto.LastName),
                new Claim(ClaimTypes.Email, userDto.Email),
                new Claim("IsEmailConfirmed", userDto.IsEmailConfirmed.ToString()),
                new Claim(SecurityStampClaim, userDto.SecurityStamp),
                new Claim(VersionClaim, userDto.ConcurrencyStamp)
            };
            foreach (var role in userDto.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(claimsIdentity);
        }
    }
}