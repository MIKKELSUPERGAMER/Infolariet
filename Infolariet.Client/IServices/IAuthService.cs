namespace Infolariet.Client.IServices
{
    // JWT (se bugs.md B6): login for admin-siderne
    public interface IAuthService
    {
        bool IsLoggedIn { get; }
        Task<bool> Login(string username, string password);
        Task<bool> TryRestoreLogin();
        Task Logout();
    }
}
