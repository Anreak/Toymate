using DAL.Implementations;
using DAL.Models;
using Shared.Constants;
using Shared.Dtos;

namespace Services.Utils
{
    public class ValidationUtils
    {
        private readonly CategoryDAO _categoryDAO;
        private readonly SellerDAO _sellerDAO;
        private readonly ProductDAO _productDAO;
        private readonly UserDAO _userDAO;

        public ValidationUtils(CategoryDAO categoryDAO, SellerDAO sellerDAO, ProductDAO productDAO, UserDAO userDAO)
        {
            _categoryDAO = categoryDAO;
            _sellerDAO = sellerDAO;
            _productDAO = productDAO;
            _userDAO = userDAO;
        }

        public async Task<bool> EnsureCategoryAndSellerExist(Product product, BaseResponseDto response)
        {
            if (await _categoryDAO.GetCategoryById(product.CategoryId) is null
                || await _sellerDAO.GetSellerById(product.SellerId) is null)
            {
                response.Result = Shared.Constants.ResultValue.NoData;
                response.Message = ErrorMessage.ProductNotFound;
                return false;
            }
            return true;
        }

        public async Task<bool> EnsureSellerExists(int sellerId, BaseResponseDto response)
        {
            if (await _sellerDAO.GetSellerById(sellerId) is null)
            {
                response.Result = Shared.Constants.ResultValue.NoData;
                response.Message = ErrorMessage.SellerNotFound;
                return false;
            }
            return true;
        }

        public async Task<bool> EnsureProductExists(int productId, BaseResponseDto response)
        {
            if (await _productDAO.GetProductById(productId) is null)
            {
                response.Result = Shared.Constants.ResultValue.NoData;
                response.Message = ErrorMessage.ProductNotFound;
                return false;
            }
            return true;
        }

        public async Task<bool> EnsureUserExists(int userId, BaseResponseDto response)
        {
            if (await _userDAO.GetUserById(userId) is null)
            {
                response.Result = Shared.Constants.ResultValue.NoData;
                response.Message = ErrorMessage.UserNotFound;
                return false;
            }
            return true;
        }
    }
}


