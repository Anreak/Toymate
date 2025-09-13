using DAL.Models;
using Shared.Dtos.ProductDtos.InDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IProductService
    {
        IQueryable<Product> GetAllProducts();
        Task<Product?> GetProductById(int productId);
        Task UpdateProduct(UpdateProductInDto product);
        Task InsertProduct(InsertProductInDto product);
        Task DeleteProduct(int productId);
    }
}
