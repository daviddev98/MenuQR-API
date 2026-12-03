using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using MenuQr.Api.Domain.Exceptions;

namespace MenuQr.Api.Presentation.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetRequiredUserId(this ClaimsPrincipal principal)
    {
        var raw = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(raw, out var userId))
        {
            throw new UnauthorizedException("Token de autenticación inválido.");
        }

        return userId;
    }
}
