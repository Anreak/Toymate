namespace Services.Interfaces
{
    public interface IEncryptionService
    {
        public Task EncryptStreamAsync(Stream inputStream, Stream outputStream);
        public Stream DecryptStream(Stream inputStream);
    }
}
