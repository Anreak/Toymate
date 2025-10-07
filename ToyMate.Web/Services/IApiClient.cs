using System.Net.Http;

namespace ToyMate.Web.Services
{
    public interface IApiClient
    {
        Task<T?> GetAsync<T>(string path);
        Task<T?> PostAsync<T>(string path, object body);
        Task<HttpResponseMessage> PostRawAsync(string path, object body);
        Task<T?> PutAsync<T>(string path, object body);
        Task DeleteAsync(string path);
    }
}
