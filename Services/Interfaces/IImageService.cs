using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public  interface IImageService
    {
        public BaseResponseDto GetProductImages(uint productId);
        Task<BaseResponseDto> SaveImageAsync(
            uint productId,
            Stream fileStream,
            string fileName,
            string contentType // Optional, but good practice
        );
        public Task<BaseResponseDto> SetEncryptedImageAsync(
            uint productId,
            Stream fileStream,
            string fileName,
            string contentType);
        public Task<Stream?> GetDecryptedImageStreamAsync(string relativePath);
        bool DeletePhysicalFile(string relativePath);
        Task<BaseResponseDto> DeleteImagesByImageId(uint id);
    }
}
