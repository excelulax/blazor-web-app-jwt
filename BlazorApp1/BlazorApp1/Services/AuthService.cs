using BlazorApp1.Models;
using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorApp1.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthenticationStateProvider _authStateProvider;

        public AuthService(IHttpClientFactory httpClientFactory, AuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClientFactory.CreateClient("ExternalAPI");
            _authStateProvider = authStateProvider;
        }

        public async Task<ApiResponse<TokenData>> LoginAsync(LoginRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/v1/Auth/login", request);

                if (!response.IsSuccessStatusCode)
                {
                    return new ApiResponse<TokenData>
                    {
                        IsSuccess = false,
                        Message = "Error en la autenticación",
                        StatusCode = (int)response.StatusCode
                    };
                }

                var result = await response.Content.ReadFromJsonAsync<ApiResponse<TokenData>>();

                if (result?.IsSuccess == true && !string.IsNullOrEmpty(result.Data?.Token))
                {
                    var provider = (ServerAuthenticationStateProvider)_authStateProvider;
                    provider.MarkUserAsAuthenticated(result.Data.Token);
                }

                return result ?? new ApiResponse<TokenData>
                {
                    IsSuccess = false,
                    Message = "Error al procesar la respuesta",
                    StatusCode = 500
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<TokenData>
                {
                    IsSuccess = false,
                    Message = $"Error: {ex.Message}",
                    StatusCode = 500
                };
            }
        }

        public void Logout()
        {
            var provider = (ServerAuthenticationStateProvider)_authStateProvider;
            provider.MarkUserAsLoggedOut();
        }
    }
}
