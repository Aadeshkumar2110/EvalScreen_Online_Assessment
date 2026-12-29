using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Text.Json;

namespace EvalScreen.Client.Services
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private ClaimsPrincipal _currentUser = new( new ClaimsIdentity() );

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            return Task.FromResult(new AuthenticationState(_currentUser));
        }

        public void MarkUserAsAuthenticated(string token)
        {
            var claims = GetClaimsFromToken(token);
            
            var identity = new ClaimsIdentity
                (
                    claims,
                    authenticationType: "Bearer",
                    nameType: ClaimTypes.Name,
                    roleType: ClaimTypes.Role
                );
            _currentUser = new ClaimsPrincipal(identity);
            NotifyAuthenticationStateChanged( GetAuthenticationStateAsync());

        }
        public void MarkUserAsLoggedOut()
        {
            _currentUser = new ClaimsPrincipal( new ClaimsIdentity());

            NotifyAuthenticationStateChanged( GetAuthenticationStateAsync());
        }

        private List<Claim> GetClaimsFromToken(string token)
        {

            var claims = new List<Claim>();
            var parts = token.Split(".");
            if (parts.Length != 3)
            {
                throw new ArgumentException("Invalid JWT token.");
            }

            var payload = parts[1].Replace("-", "+").Replace("_", "/");
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

            var jsonBytes = Convert.FromBase64String(payload);

            using var document = JsonDocument.Parse(jsonBytes);
            var root = document.RootElement;
            string? userName = null;
            foreach(var key in new[] { ClaimTypes.Name, "Uniques_name","name", "email" })
            {

                if(root.TryGetProperty(key, out var value))
                {
                    userName = value.GetString();
                    if (!string.IsNullOrWhiteSpace(userName))
                        break;
                }
            
            }
            if (!string.IsNullOrWhiteSpace(userName))
            {
               claims.Add(new Claim(ClaimTypes.Name, userName));
            }
            
            if(root.TryGetProperty("email", out var email))
            {
                claims.Add(new Claim(ClaimTypes.Email, email.GetString() ?? ""));
            }

            if (root.TryGetProperty("sub", out var subject))
            {
                claims.Add(new Claim(
                    ClaimTypes.NameIdentifier,
                    subject.GetString() ?? ""));
            }

            
            foreach (var roleKey in new[] { ClaimTypes.Role, "role", "roles" })
            {
                if (!root.TryGetProperty(roleKey, out var roleValue))
                    continue;

                if (roleValue.ValueKind == JsonValueKind.Array)
                {
                    foreach (var role in roleValue.EnumerateArray())
                    {
                        var roleName = role.GetString();

                        if (!string.IsNullOrWhiteSpace(roleName))
                            claims.Add(new Claim(ClaimTypes.Role, roleName));
                    }
                }
                else if (roleValue.ValueKind == JsonValueKind.String)
                {
                    var roleName = roleValue.GetString();

                    if (!string.IsNullOrWhiteSpace(roleName))
                        claims.Add(new Claim(ClaimTypes.Role, roleName));
                }
            }

            return claims;
        }

    }
}
