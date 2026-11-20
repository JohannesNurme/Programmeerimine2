namespace KooliProjekt.Application.Security;

public class JwtSettings
{
    public string Issuer { get; set; } = "KooliProjekt.WebAPI";
    public string Audience { get; set; } = "KooliProjekt.Client";
    public string Secret { get; set; } = string.Empty;
    public int ExpiresMinutes { get; set; } = 60;
}
