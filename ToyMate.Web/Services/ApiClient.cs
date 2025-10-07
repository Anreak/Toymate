using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace ToyMate.Web.Services
{
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _http;

        public ApiClient(HttpClient http, IOptions<ApiOptions> opt)
        {
            _http = http;
            _http.BaseAddress = new Uri(opt.Value.BaseUrl);
        }

        public async Task<T?> GetAsync<T>(string path)
        {
            var res = await _http.GetAsync(path);
            if (!res.IsSuccessStatusCode) return default; 
            return await res.Content.ReadFromJsonAsync<T>();
        }


        public async Task<T?> PostAsync<T>(string path, object body)
        {
            var res = await _http.PostAsJsonAsync(path, body);
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadFromJsonAsync<T>();
        }

        public Task<HttpResponseMessage> PostRawAsync(string path, object body)
            => _http.PostAsJsonAsync(path, body);

        public async Task<T?> PutAsync<T>(string path, object body)
        {
            var res = await _http.PutAsJsonAsync(path, body);
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadFromJsonAsync<T>();
        }

        public async Task DeleteAsync(string path)
        {
            var res = await _http.DeleteAsync(path);
            res.EnsureSuccessStatusCode();
        }
    }
}
