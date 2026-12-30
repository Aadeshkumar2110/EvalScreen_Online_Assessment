
using EvalScreen.Client.Models.Dtos;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Net.Http.Headers;

namespace EvalScreen.Client.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ProtectedLocalStorage _localStorage;
        private readonly ProtectedSessionStorage _sessionStorage;

        public AuthService(
            HttpClient httpClient,
            ProtectedLocalStorage localStorage,
            ProtectedSessionStorage sessionStorage)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
            _sessionStorage = sessionStorage;
        }

     
        public async Task<HttpResponseMessage> RegisterAsync(RegisterDto model)
        {
            return await _httpClient.PostAsJsonAsync(
                "api/Auth/register", model);
        }

     
        public async Task<HttpResponseMessage> LoginAsync(LoginDto model)
        {
            return await _httpClient.PostAsJsonAsync(
                "api/Auth/login", model);
        }

    
        public async Task SaveTokenAsync(string token, bool rememberMe)
        {
            if (rememberMe)
            {
                await _localStorage.SetAsync("authToken", token);
                await _sessionStorage.DeleteAsync("authToken");
            }
            else
            {
                await _sessionStorage.SetAsync("authToken", token);
                await _localStorage.DeleteAsync("authToken");
            }

            SetBearerToken(token);
        }

    
        public async Task<string?> GetTokenAsync()
        {
            var localToken =
                await _localStorage.GetAsync<string>("authToken");

            if (localToken.Success &&
                !string.IsNullOrWhiteSpace(localToken.Value))
            {
                return localToken.Value;
            }

            var sessionToken =
                await _sessionStorage.GetAsync<string>("authToken");

            if (sessionToken.Success &&
                !string.IsNullOrWhiteSpace(sessionToken.Value))
            {
                return sessionToken.Value;
            }

            return null;
        }

     
        public void SetBearerToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

       public async Task RemoveTokenAsync()
        {
            await _localStorage.DeleteAsync("authToken");
            await _sessionStorage.DeleteAsync("authToken");

            ClearBearerToken();
        }

      
        public void ClearBearerToken()
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
    }
}
