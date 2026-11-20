using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace KooliProjekt.Application.Security;

public class WebUserProvider : IUserProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public WebUserProvider(IHttpContextAccessor httpContextAccessor) => _httpContextAccessor = httpContextAccessor;

    public int? UserId
    {
        get
        {
            var value = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var id) ? id : null;
        }
    }

    public bool IsAdmin => _httpContextAccessor.HttpContext?.User.IsInRole("Admin") == true;
}
