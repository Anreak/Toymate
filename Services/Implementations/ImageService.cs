using DAL.Implementations;
using DAL.Models;
using Microsoft.Extensions.Hosting;
using Services.Interfaces;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.ProductDtos.InDto;
using System.Security.Cryptography;

namespace Services.Implementations
{
    public class ImageService : IImageService
    {
        private readonly ProductimageDAO _context;
        private readonly string _customFilesRoot;
        private readonly IEncryptionService _encryptionService;

        public ImageService(IHostEnvironment hostEnvironment, ProductimageDAO context, IEncryptionService encryptionService)
        {
            _context = context;
            // Use the same path defined in Program.cs
            _customFilesRoot = Path.Combine(hostEnvironment.ContentRootPath, "ProductFiles");

            if (!Directory.Exists(_customFilesRoot))
            {
                Directory.CreateDirectory(_customFilesRoot);

            }

            _encryptionService = encryptionService;
        }

        // =========================================================================
        // NEW METHOD 1: Save and Encrypt the Image
        // =========================================================================
        /// <summary>
        /// Validates, encrypts, and saves the image file to the secure local storage.
        /// </summary>
        public async Task<BaseResponseDto> SetEncryptedImageAsync(
            uint productId,
            Stream fileStream,
            string fileName,
            string contentType)
        {
            BaseResponseDto response = new();

            // 1. Initial Checks
            if (await _context.GetCount(productId) >= 12)
            {
                response.Result = ResultValue.Failed;
                response.Message = "Image limit reached. Maximum of 12 images allowed per product.";
                return response;
            }

            if (!IsValidFile(fileStream, fileName, contentType))
            {
                response.Result = ResultValue.Failed;
                response.Message = "Invalid file upload attempt detected. File signature or extension is invalid.";
                return response;
            }

            // 2. Define paths and file name
            var imageDirectory = "images";
            var absoluteUploadsFolder = Path.Combine(_customFilesRoot, imageDirectory);

            if (!Directory.Exists(absoluteUploadsFolder))
            {
                Directory.CreateDirectory(absoluteUploadsFolder);
            }

            // Use the passed-in fileName to get the correct extension
            var extension = Path.GetExtension(fileName);
            // NOTE: The unique file name is CRITICAL for security (Path Traversal prevention).
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var absoluteFilePath = Path.Combine(absoluteUploadsFolder, uniqueFileName);
            // This is the URL path stored in the database
            var relativePath = Path.Combine(imageDirectory, uniqueFileName).Replace("\\", "/");

            // IMPORTANT: Reset stream position to the beginning after the Magic Number check
            if (fileStream.CanSeek)
            {
                fileStream.Seek(0, SeekOrigin.Begin);
            }
            else
            {
                response.Message = "Image Corrupted or non-seekable stream.";
                response.Result = ResultValue.Failed;
                return response;
            }

            // 3. Encrypt and Save the file
            try
            {
                using (var outputStream = new FileStream(absoluteFilePath, FileMode.Create))
                {
                    // Encrypt the content from the input Stream and write the encrypted data to the FileStream
                    await _encryptionService.EncryptStreamAsync(fileStream, outputStream);
                }
            }
            catch (Exception ex)
            {
                // Log the exception (e.g., encryption failure, disk write error)
                response.Message = "An error occurred during file encryption and saving.";
                response.Result = ResultValue.Failed;
                return response;
            }


            // 4. Create and save the new database record
            var maxOrder = await _context.GetMaxOrders(productId);
            var nextOrder = maxOrder + 1;

            var newImage = new Productimage
            {
                ProductId = productId,
                ImageUrl = relativePath, // Store the relative, unique path
                DisplayOrder = nextOrder
            };

            await _context.InsertImage(newImage);

            response.Result = ResultValue.Success;
            response.Data = relativePath;

            return response;
        }

        public async Task<Stream?> GetDecryptedImageStreamAsync(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return null;
            }

            // Path traversal defense (ensuring the path is safe before combining)
            if (relativePath.Contains("..") || relativePath.StartsWith("/") || relativePath.StartsWith("\\"))
            {
                // Log path traversal attempt!
                return null;
            }

            var absoluteFilePath = Path.Combine(_customFilesRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));

            if (!System.IO.File.Exists(absoluteFilePath))
            {
                return null;
            }

            // Read the encrypted file data from disk
            using (var encryptedFileStream = new FileStream(absoluteFilePath, FileMode.Open, FileAccess.Read))
            {
                try
                {
                    // Decrypt the stream into a MemoryStream and return it
                    return _encryptionService.DecryptStream(encryptedFileStream);
                }
                catch (CryptographicException)
                {
                    // CRITICAL: Log a decryption failure (indicates file corruption or key mismatch)
                    return null;
                }
                catch (Exception)
                {
                    // Log other read/stream errors
                    return null;
                }
            }
        }

        public BaseResponseDto GetProductImages(uint productId)
        {
            var response = new BaseResponseDto();
            try
            {
                var images = _context.GetImagesByProductId(productId);
                if (images == null || !images.Any())
                {
                    response.Result = ResultValue.NoData;
                    response.Message = "No images found for the given product ID.";
                    return response;
                }
                var result = images.Select(img => new ProductImagesOutDto
                {
                    Id = img.Id,
                    ProductId = img.ProductId,
                    ImageUrl = img.ImageUrl,
                    DisplayOrder = img.DisplayOrder
                }).ToList();
                response.Data = images;
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }
            return response;
        }

        public async Task<BaseResponseDto> SaveImageAsync(
            uint productId,
            Stream fileStream,
            string fileName,
            string contentType) // Note: contentType isn't strictly needed for saving, but included for completeness
        {
            BaseResponseDto response = new();

            if (await _context.GetCount(productId) >= 12)
            {
                response.Result = ResultValue.Failed;
                response.Message = "Image limit reached. Maximum of 12 images allowed per product.";
                return response;
            }

            if (!IsValidFile(fileStream, fileName, contentType))
            {
                response.Result = ResultValue.Failed;
                response.Message = "Invalid file upload attempt detected.";
                return response;
            }

            // 1. Define paths and file name
            var imageDirectory = "images";
            var absoluteUploadsFolder = Path.Combine(_customFilesRoot, imageDirectory);

            if (!Directory.Exists(absoluteUploadsFolder))
            {
                Directory.CreateDirectory(absoluteUploadsFolder);
            }

            // Use the passed-in fileName to get the correct extension
            var extension = Path.GetExtension(fileName);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var absoluteFilePath = Path.Combine(absoluteUploadsFolder, uniqueFileName);
            var relativePath = Path.Combine(imageDirectory, uniqueFileName).Replace("\\", "/");

            if (fileStream.CanSeek)
            {
                fileStream.Seek(0, SeekOrigin.Begin);
            }
            else
            {
                response.Message = "Image Corrupted";
                response.Result = ResultValue.Failed;
                return response;
            }

            // 2. Save the file from the Stream
            using (var outputStream = new FileStream(absoluteFilePath, FileMode.Create))
            {
                // Copy the content from the input Stream to the output FileStream
                await fileStream.CopyToAsync(outputStream);
            }

            // 3. Create and save the new database record (same as before)
            var maxOrder = await _context.GetMaxOrders(productId);

            var nextOrder = maxOrder + 1;

            var newImage = new Productimage
            {
                ProductId = productId,
                ImageUrl = relativePath,
                DisplayOrder = nextOrder
            };

            await _context.InsertImage(newImage);

            response.Result = ResultValue.Success;
            response.Data = relativePath;

            return response;
        }

        // ... DeletePhysicalFile method remains the same ...
        public bool DeletePhysicalFile(string relativePath)
        {
            // ... (The code from the previous response for deletion) ...
            var absolutePath = Path.Combine(_customFilesRoot, relativePath);

            if (System.IO.File.Exists(absolutePath))
            {
                try
                {
                    System.IO.File.Delete(absolutePath);
                    return true;
                }
                catch (Exception)
                {
                    // Log and return false on failure
                    return false;
                }
            }
            return false;
        }

        public async Task<BaseResponseDto> DeleteImagesByImageId(uint id)
        {
            var response = new BaseResponseDto();
            try
            {
                var image = await _context.GetImageById(id);
                if (image == null)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "No images found for the given product ID.";
                    return response;
                }
                // Delete physical file
                if (!string.IsNullOrEmpty(image.ImageUrl))
                {
                    DeletePhysicalFile(image.ImageUrl);
                }
                // Delete database records
                var deleteResult = await _context.DeleteImage(image);
                if (deleteResult == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "No database records were deleted.";
                    return response;
                }
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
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
