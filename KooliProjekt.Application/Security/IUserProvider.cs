namespace KooliProjekt.Application.Security;

public interface IUserProvider
{
    int? UserId { get; }
    bool IsAdmin { get; }
}
