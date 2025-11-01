using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Shared.Constants;
using Shared.Dtos;
using System.Security.Cryptography;
using CloudinaryDotNet; // New!
using CloudinaryDotNet.Actions; // New!
using Microsoft.Extensions.Configuration;

namespace Services.Implementations
{
    public class ImageService : IImageService
    {
        private readonly ProductimageDAO _context;
        private readonly SellerdetailDAO _sellerContext;
        private readonly IEncryptionService _encryptionService;

        // NEW: Cloudinary client
        private readonly Cloudinary _cloudinary;
        private readonly string _cloudName; // Useful for generating URLs

        // Constructor changes to use Cloudinary and IConfiguration
        public ImageService(
            Cloudinary cloudinary, // New
            IConfiguration configuration, // New
            ProductimageDAO context,
            IEncryptionService encryptionService,
            SellerdetailDAO sellerContext)
        {
            _context = context;
            _cloudinary = cloudinary;
            _encryptionService = encryptionService;
            _sellerContext = sellerContext;

            _cloudName = configuration["Cloudinary:CloudName"]
                          ?? throw new InvalidOperationException("Cloudinary:CloudName not configured.");
        }

        public async Task<BaseResponseDto> DeleteEncryptedImageAsync(string publicId)
        {
            BaseResponseDto response = new();

            if (string.IsNullOrWhiteSpace(publicId))
            {
                response.Result = ResultValue.Failed;
                response.Message = "ID công khai không được để trống hoặc rỗng khi xóa.";
                return response;
            }

            try
            {
                // Cloudinary uses the DestroyParams to delete a resource.
                var destroyParams = new DeletionParams(publicId)
                {
                    // Specify the resource type as 'raw' because the file was uploaded as RAW
                    ResourceType = ResourceType.Raw,
                    // Specify the type as 'private' because the file was uploaded with Type = "private"
                    Type = "private"
                };

                var destroyResult = await _cloudinary.DestroyAsync(destroyParams);

                // Check the result status. A status of "ok" means the file was deleted successfully.
                // A status of "not found" is also a success from the perspective of "file is gone."
                if (destroyResult.Result == "ok" || destroyResult.Result == "not found")
                {
                    response.Result = ResultValue.Success;
                    response.Message = $"Tệp '{publicId}' đã được xóa thành công.";
                    // You might want to set response.Data to the destroy result for diagnostics, 
                    // but keeping it simple for this response.
                }
                else
                {
                    // Handle other potential errors (e.g., API limits, Cloudinary server errors)
                    response.Result = ResultValue.Failed;
                    response.Message = $"Xóa trên Cloudinary thất bại đối với ID '{publicId}'. Trạng thái: {destroyResult.Result}. Lỗi: {destroyResult.Error?.Message}";
                    return response;
                }
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                response.Message = $"Đã xảy ra lỗi trong quá trình xóa tệp đối với ID công khai '{publicId}'.";
                response.Result = ResultValue.Failed;
                return response;
            }

            return response;
        }


        public async Task<BaseResponseDto> SetEncryptedImageAsync(
            Stream fileStream,
            string fileName,
            string contentType)
        {
            BaseResponseDto response = new();

            if (!IsValidFile(fileStream, fileName, contentType))
            {
                response.Result = ResultValue.Failed;
                response.Message = "Phát hiện nỗ lực tải lên tệp không hợp lệ. Chữ ký hoặc phần mở rộng tệp không hợp lệ.";
                return response;
            }

            if (fileStream.CanSeek)
            {
                fileStream.Seek(0, SeekOrigin.Begin);
            }
            else
            {
                response.Message = "Hình ảnh bị hỏng hoặc luồng không thể tìm kiếm.";
                response.Result = ResultValue.Failed;
                return response;
            }

            var uniquePublicId = $"filexps/{Guid.NewGuid()}";

            string fileDescriptionName = System.IO.Path.GetFileNameWithoutExtension(fileName)
                                     ?? "file"; // Use a safe name
            try
            {
                // 1. Encrypt the data into a MemoryStream
                using (var encryptedStream = new MemoryStream())
                {
                    await _encryptionService.EncryptStreamAsync(fileStream, encryptedStream);
                    encryptedStream.Seek(0, SeekOrigin.Begin);
                    // 2. Upload the encrypted stream as a private RAW file to Cloudinary
                    var uploadParams = new RawUploadParams()
                    {
                        File = new FileDescription(fileDescriptionName, encryptedStream),
                        PublicId = uniquePublicId,
                        // This makes the file inaccessible via a simple URL, requiring a secure signed URL
                        Type = "private"
                    };

                    var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                    if (uploadResult.Error != null)
                    {
                        response.Message = $"Tải lên Cloudinary thất bại: {uploadResult.Error.Message}";
                        response.Result = ResultValue.Failed;
                        return response;
                    }
                } // MemoryStream is disposed
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                response.Message = "Đã xảy ra lỗi trong quá trình mã hóa tệp và lưu vào Cloudinary.";
                response.Result = ResultValue.Failed;
                return response;
            }

            response.Result = ResultValue.Success;
            response.Data = uniquePublicId; // Store the Public ID
            return response;
        }

        // --------------------------------------------------------------------------------------------------
        // --- GetDecryptedImageStreamAsync (Retrieving and Decrypting from Cloudinary) ---------------------
        // --------------------------------------------------------------------------------------------------
        public async Task<Stream?> GetDecryptedImageStreamAsync(string publicId)
        {
            if (string.IsNullOrWhiteSpace(publicId)) return null;

            try
            {
                var signedUrl = _cloudinary.Api.Url
                    .ResourceType("raw")
                    .Type("private")
                    .Signed(true)
                    .BuildUrl(publicId);

                // 2. Download the file content (the encrypted stream)
                using (var httpClient = new HttpClient())
                {
                    // Download from the SECURE, SIGNED URL
                    var encryptedFileStream = await httpClient.GetStreamAsync(signedUrl);

                    // 3. Decrypt the downloaded stream
                    return await _encryptionService.DecryptStreamAsync(encryptedFileStream);
                }
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                return null;
            }
        }

        public async Task<BaseResponseDto> SaveImageAsync(
            uint productId,
            Stream fileStream,
            string fileName,
            string contentType)
        {
            BaseResponseDto response = new();

            // ... (Image limit and validation checks remain the same) ...
            if (await _context.GetCount(productId) >= 12)
            {
                response.Result = ResultValue.Failed;
                response.Message = "Đã đạt giới hạn hình ảnh. Tối đa 12 hình ảnh được phép cho mỗi sản phẩm.";
                return response;
            }
            if (!IsValidFile(fileStream, fileName, contentType))
            {
                response.Result = ResultValue.Failed;
                response.Message = "Phát hiện nỗ lực tải lên tệp không hợp lệ.";
                return response;
            }
            // ... (End of validation checks) ...

            // 1. Define the unique Public ID (like the S3 Key)
            var folder = "product_images";
            var uniquePublicId = $"{folder}/{Guid.NewGuid()}";

            if (fileStream.CanSeek)
            {
                fileStream.Seek(0, SeekOrigin.Begin);
            }
            else
            {
                response.Message = "Hình ảnh bị hỏng hoặc luồng không thể tìm kiếm.";
                response.Result = ResultValue.Failed;
                return response;
            }

            try
            {
                // 2. UPLOAD TO CLOUDINARY
                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(fileName, fileStream),
                    PublicId = uniquePublicId,
                    // Optional: You can specify transformations on upload if needed
                    // Transformation = new Transformation().Width(500).Crop("limit")
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                if (uploadResult.Error != null)
                {
                    response.Message = $"Tải lên Cloudinary thất bại: {uploadResult.Error.Message}";
                    response.Result = ResultValue.Failed;
                    return response;
                }
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                response.Message = "Đã xảy ra lỗi trong quá trình tải lên Cloudinary.";
                response.Result = ResultValue.Failed;
                return response;
            }


            // 3. Create and save the new database record
            var maxOrder = await _context.GetMaxOrders(productId);
            var nextOrder = maxOrder + 1;

            var newImage = new Productimage
            {
                ProductId = productId,
                ImageUrl = uniquePublicId, // Store the Public ID
                DisplayOrder = nextOrder
            };

            await _context.InsertImage(newImage);

            response.Result = ResultValue.Success;
            response.Data = uniquePublicId;

            return response;
        }

        public bool DeletePhysicalFile(string publicId)
        {
            if (string.IsNullOrEmpty(publicId)) return true; // Nothing to delete

            try
            {
                // The DeleteResourcesParams takes a list of public IDs
                var deletionParams = new DelResParams()
                {
                    PublicIds = new List<string> { publicId },
                    // Set ResourceType to "raw" if deleting files uploaded by SetEncryptedImageAsync
                    ResourceType = ResourceType.Image
                };

                var deletionResult = _cloudinary.DeleteResources(deletionParams);

                return deletionResult.Error == null;
            }
            catch (Exception)
            {
                // Log and return false on failure
                return false;
            }
        }

        // --------------------------------------------------------------------------------------------------
        // --- DeleteImagesByImageId (This is a simplified version, assuming DeletePhysicalFile is updated) ---
        // --------------------------------------------------------------------------------------------------
        public async Task<BaseResponseDto> DeleteImagesByImageId(uint id)
        {
            var response = new BaseResponseDto();
            try
            {
                var image = await _context.GetImageById(id);
                if (image == null)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "Không tìm thấy hình ảnh nào cho ID sản phẩm đã cho.";
                    return response;
                }
                // Delete physical file (now from S3)
                if (!string.IsNullOrEmpty(image.ImageUrl))
                {
                    // image.ImageUrl is now the S3 Key
                    DeletePhysicalFile(image.ImageUrl);
                }
                // Delete database records
                var deleteResult = await _context.DeleteImage(image);
                if (deleteResult == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "Không có bản ghi cơ sở dữ liệu nào được xóa.";
                    return response;
                }
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = "Lỗi máy chủ."; // Assuming ErrorMessage.ServerError translates to "Lỗi máy chủ."
            }
            return response;
        }

        #region validation
        // Define the allowed file extensions and their corresponding file signatures (Magic Numbers).
        // This is the core of the defense against spoofed extensions.
        private static readonly Dictionary<string, byte[]> _allowedSignatures = new Dictionary<string, byte[]>
    {
        // Image Types
        { ".jpg", new byte[] { 0xFF, 0xD8, 0xFF } }, // JPEG/JPG
        { ".jpeg", new byte[] { 0xFF, 0xD8, 0xFF } }, // JPEG/JPG (Same signature)
        { ".png", new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } }, // PNG
        { ".gif", new byte[] { 0x47, 0x49, 0x46, 0x38 } }, // GIF
        
        // Document Types (Example only; adjust for your needs)
        { ".pdf", new byte[] { 0x25, 0x50, 0x44, 0x46 } } // PDF
    };

        // A whitelist of allowed MIME types for secondary validation.
        private static readonly string[] _allowedMimeTypes = new string[]
        {
        "image/jpeg",
        "image/png",
        "image/gif",
        "application/pdf"
            // Add other allowed MIME types here
        };

        /// <summary>
        /// Performs a multi-layered validation on a file stream and its metadata.
        /// </summary>
        /// <param name="fileStream">The stream containing the file's raw binary data.</param>
        /// <param name="fileName">The original file name.</param>
        /// <param name="contentType">The MIME type from the request header.</param>
        /// <returns>True if the file passes all security checks, false otherwise.</returns>
        public static bool IsValidFile(Stream fileStream, string fileName, string contentType)
        {
            // 0. Initial Stream and Size Check
            if (fileStream == null || fileStream.Length == 0)
            {
                // Log this attempt
                return false;
            }

            // --- Layer 1: Whitelist Extension and Sanitize Filename ---
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            // a. Check if extension is allowed AND has a known signature to check against
            if (!IsExtensionAllowed(extension))
            {
                // Log attempt to use blocked extension
                return false;
            }

            // b. Simple path traversal check (Note: Renaming the file later is the primary defense)
            if (fileName.Contains("..") || fileName.Contains('/') || fileName.Contains('\\'))
            {
                // Log path traversal attempt
                return false;
            }

            // --- Layer 2: Validate Content-Type and Magic Number ---

            // a. Check Content-Type (Easy to spoof, but good for filtering obvious garbage)
            if (!_allowedMimeTypes.Contains(contentType.ToLowerInvariant()))
            {
                // Log mismatching Content-Type
                return false;
            }

            // b. **CRITICAL: Magic Number Check**
            if (!IsMagicNumberValid(fileStream, extension))
            {
                // Log file signature mismatch (Spoofed file detected!)
                return false;
            }

            // If all checks pass, the file is highly likely to be legitimate.
            return true;
        }

        private static bool IsExtensionAllowed(string extension)
        {
            return _allowedSignatures.ContainsKey(extension);
        }

        private static bool IsMagicNumberValid(Stream fileStream, string extension)
        {
            if (!_allowedSignatures.TryGetValue(extension, out var signature))
            {
                // This should not happen if IsExtensionAllowed passed, but as a safeguard.
                return false;
            }

            // The file must be at least as long as its signature
            if (fileStream.Length < signature.Length) return false;

            // Ensure we read from the beginning of the stream
            fileStream.Seek(0, SeekOrigin.Begin);

            var header = new byte[signature.Length];

            // Read the first N bytes of the stream
            int bytesRead = fileStream.Read(header, 0, signature.Length);

            // Check if we read the full signature length
            if (bytesRead != signature.Length) return false;

            // Compare the read bytes to the known magic number
            return header.SequenceEqual(signature);
        }
        #endregion
    }
}
public static class ImageUrlHelper
{
    public static string GetCloudinaryImageUrl(Cloudinary cloudinary, string publicId)
    {
        if (string.IsNullOrWhiteSpace(publicId)) return string.Empty;

        // This method is STATIC and takes all dependencies as parameters.
        return cloudinary.Api.UrlImgUp
            .BuildUrl(publicId);
    }
}
