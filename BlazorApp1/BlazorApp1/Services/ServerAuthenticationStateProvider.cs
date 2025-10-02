using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BlazorApp1.Services
{
    public class ServerAuthenticationStateProvider : RevalidatingServerAuthenticationStateProvider
    {
        private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());
        private string? _currentToken;

        public ServerAuthenticationStateProvider(ILoggerFactory loggerFactory)
            : base(loggerFactory)
        {
        }

        protected override TimeSpan RevalidationInterval => TimeSpan.FromMinutes(30);

        protected override Task<bool> ValidateAuthenticationStateAsync(
            AuthenticationState authenticationState, CancellationToken cancellationToken)
        {
            // Aquí puedes validar si el token sigue siendo válido
            if (string.IsNullOrEmpty(_currentToken))
                return Task.FromResult(false);

            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(_currentToken))
                return Task.FromResult(false);

            var jwtToken = handler.ReadJwtToken(_currentToken);

            // Verificar si el token expiró
            if (jwtToken.ValidTo < DateTime.UtcNow)
                return Task.FromResult(false);

            return Task.FromResult(true);
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            return Task.FromResult(new AuthenticationState(_currentUser));
        }

        public void MarkUserAsAuthenticated(string token)
        {
            _currentToken = token;

            var handler = new JwtSecurityTokenHandler();

            if (!handler.CanReadToken(token))
            {
                _currentUser = new ClaimsPrincipal(new ClaimsIdentity());
                NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_currentUser)));
                return;
            }

            var jwtToken = handler.ReadJwtToken(token);
            var claims = jwtToken.Claims.ToList();

            // Agregar el nombre del usuario si existe el claim email
            var emailClaim = claims.FirstOrDefault(c => c.Type == "email");
            if (emailClaim != null && !claims.Any(c => c.Type == ClaimTypes.Name))
            {
                claims.Add(new Claim(ClaimTypes.Name, emailClaim.Value));
            }

            var identity = new ClaimsIdentity(claims, "jwt");
            _currentUser = new ClaimsPrincipal(identity);

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_currentUser)));
        }

        public void MarkUserAsLoggedOut()
        {
            _currentToken = null;
            _currentUser = new ClaimsPrincipal(new ClaimsIdentity());
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_currentUser)));
        }

        public string? GetCurrentToken() => _currentToken;
    }
}
