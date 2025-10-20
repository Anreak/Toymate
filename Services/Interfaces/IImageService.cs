using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public  interface IImageService
    {
        Task<BaseResponseDto> DeleteEncryptedImageAsync(string publicId);
        Task<BaseResponseDto> SaveImageAsync(
            uint productId,
            Stream fileStream,
            string fileName,
            string contentType 
        );
        public Task<BaseResponseDto> SetEncryptedImageAsync(
            Stream fileStream,
            string fileName,
            string contentType);
        public Task<Stream?> GetDecryptedImageStreamAsync(string relativePath);
        bool DeletePhysicalFile(string relativePath);
        Task<BaseResponseDto> DeleteImagesByImageId(uint id);
    }
}
