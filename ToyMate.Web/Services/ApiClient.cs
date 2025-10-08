using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace ToyMate.Web.Services
{
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _http;
        public string BaseUrl { get; }

        public ApiClient(HttpClient http, IOptions<ApiOptions> opt)
        {
            _http = http;
            BaseUrl = opt.Value.BaseUrl.TrimEnd('/');
            _http.BaseAddress = new Uri(BaseUrl);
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
            if (typeof(T) == typeof(object)) return default;
            return await res.Content.ReadFromJsonAsync<T>();
        }

        public Task<HttpResponseMessage> PostRawAsync(string path, object body)
            => _http.PostAsJsonAsync(path, body);

        public async Task<T?> PutAsync<T>(string path, object body)
        {
            var res = await _http.PutAsJsonAsync(path, body);
            res.EnsureSuccessStatusCode();
            if (typeof(T) == typeof(object)) return default;
            return await res.Content.ReadFromJsonAsync<T>();
        }

        public async Task DeleteAsync(string path)
        {
            var res = await _http.DeleteAsync(path);
            res.EnsureSuccessStatusCode();
        }

        public async Task<T?> PostMultipartAsync<T>(string path, Stream fileStream, string fileName, string formField = "file")
        {
            using var content = new MultipartFormDataContent();
            var streamContent = new StreamContent(fileStream);
            content.Add(streamContent, formField, fileName);

            var res = await _http.PostAsync(path, content);
            res.EnsureSuccessStatusCode();
            if (typeof(T) == typeof(object)) return default;
            return await res.Content.ReadFromJsonAsync<T>();
        }
    }
}
