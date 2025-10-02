using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorApp1.Client.Services
{
    public class ClientAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthenticationStateProvider _authStateProvider;

        public ClientAuthService(HttpClient httpClient, AuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _authStateProvider = authStateProvider;
        }

        public async Task LogoutAsync()
        {
            if (_authStateProvider is ClientAuthenticationStateProvider provider)
            {
                await provider.MarkUserAsLoggedOut();
            }
        }
    }
}
