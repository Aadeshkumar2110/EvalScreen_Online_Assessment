using EvalScreen.Client.Models.Dtos;
using System.Net.Http.Headers;

namespace EvalScreen.Client.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient _httpClient)
        {
            this._httpClient = _httpClient;
        }

        public async Task<HttpResponseMessage> RegisterAsync(RegisterDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/register", model);
            return response;
        }

        public async Task<HttpResponseMessage> LoginAsync(LoginDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/login", model);
            return response;
        }
        public void SetBearerToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(token);
        }

        public void ClearBearerToken()
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

    }
}
