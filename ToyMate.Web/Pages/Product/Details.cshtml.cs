using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ToyMate.Web.Models.Dtos;
using ToyMate.Web.Services;

namespace ToyMate.Web.Pages.Product
{
    public class DetailsModel : PageModel
    {
        private readonly CatalogClient _catalog;
        private readonly ISessionCartService _cart;

        public ProductDetailsDto? Product { get; set; }

        public DetailsModel(CatalogClient catalog, ISessionCartService cart)
        {
            _catalog = catalog;
            _cart = cart;
        }

        public async Task<IActionResult> OnGet(int id) 
        {
            Product = await _catalog.GetDetailsAsync(id);
            if (Product == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAddToCart(int productId, int qty = 1)
        {
            var p = await _catalog.GetDetailsAsync(productId);
            if (p != null)
            {
                _cart.Add((uint)productId, p.Name, p.Images.FirstOrDefault(), p.Price, qty);
            }
            return RedirectToPage("/Cart/Index");
        }
    }
}
