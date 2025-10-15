namespace Services.Interfaces
{
    public interface IEncryptionService
    {
        public Task EncryptStreamAsync(Stream inputStream, Stream outputStream);
        public Task<Stream> DecryptStreamAsync(Stream inputStream);
    }
}
