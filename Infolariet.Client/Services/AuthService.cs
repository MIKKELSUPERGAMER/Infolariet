using Infolariet.Client.IServices;
using Infolariet.Shared.DTO;
using Microsoft.JSInterop;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Infolariet.Client.Services
{
    // JWT (se bugs.md B6): logger ind via API'en og husker token'et.
    // Token'et sættes på den fælles HttpClient, så alle de andre services sender det med automatisk.
    // Det gemmes i sessionStorage, så man bliver ved med at være logget ind hvis siden genindlæses,
    // men bliver logget ud når fanen lukkes.
    public class AuthService : IAuthService
    {
        private readonly HttpClient httpClient;
        private readonly IJSRuntime js;
        private string baseAPIURL = "https://localhost:9901/";

        private const string TokenKey = "infolariet.token";
        private const string ExpiresKey = "infolariet.expires";

        private DateTime expiresAtUtc = DateTime.MinValue;

        public AuthService(HttpClient httpClient, IJSRuntime js)
        {
            this.httpClient = httpClient;
            this.js = js;
        }

        public bool IsLoggedIn => httpClient.DefaultRequestHeaders.Authorization != null && DateTime.UtcNow < expiresAtUtc;

        public async Task<bool> Login(string username, string password)
        {
            var response = await httpClient.PostAsJsonAsync(baseAPIURL + "api/admin/login", new LoginDTO(username, password));
            if (!response.IsSuccessStatusCode) return false; // 401 = forkert brugernavn eller kode

            LoginResponseDTO? login = await response.Content.ReadFromJsonAsync<LoginResponseDTO>();
            if (login == null) return false;

            await js.InvokeVoidAsync("sessionStorage.setItem", TokenKey, login.Token);
            await js.InvokeVoidAsync("sessionStorage.setItem", ExpiresKey, login.ExpiresAtUtc.ToString("o"));
            UseToken(login.Token, login.ExpiresAtUtc);
            return true;
        }

        // Kaldes af AdminLayout: henter token'et fra sessionStorage efter en genindlæsning
        public async Task<bool> TryRestoreLogin()
        {
            if (IsLoggedIn) return true;

            string? token = await js.InvokeAsync<string?>("sessionStorage.getItem", TokenKey);
            string? expires = await js.InvokeAsync<string?>("sessionStorage.getItem", ExpiresKey);

            if (string.IsNullOrEmpty(token) || !DateTime.TryParse(expires, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime expiresAt))
                return false;

            if (DateTime.UtcNow >= expiresAt)
            {
                await Logout(); // udløbet
                return false;
            }

            UseToken(token, expiresAt);
            return true;
        }

        public async Task Logout()
        {
            httpClient.DefaultRequestHeaders.Authorization = null;
            expiresAtUtc = DateTime.MinValue;
            await js.InvokeVoidAsync("sessionStorage.removeItem", TokenKey);
            await js.InvokeVoidAsync("sessionStorage.removeItem", ExpiresKey);
        }

        private void UseToken(string token, DateTime expires)
        {
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            expiresAtUtc = expires.ToUniversalTime();
        }
    }
}
