using System.Net.Http;

namespace ToyMate.Web.Services
{
    public interface IApiClient
    {
        string BaseUrl { get; }

        Task<T?> GetAsync<T>(string path);
        Task<T?> PostAsync<T>(string path, object body);
        Task<HttpResponseMessage> PostRawAsync(string path, object body);
        Task<T?> PutAsync<T>(string path, object body);
        Task DeleteAsync(string path);

        Task<T?> PostMultipartAsync<T>(string path, Stream fileStream, string fileName, string formField = "file");
    }
}
