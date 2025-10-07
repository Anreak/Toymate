using System.Text.Json;
using ToyMate.Web.Models.Dtos;

namespace ToyMate.Web.Services
{
    public interface ISessionCartService
    {
        CartDto Get();
        void Add(uint productId, string name, string? imageUrl, decimal price, int qty);
        void Update(uint itemId, int qty);
        void Remove(uint itemId);
        void Clear();
    }

    public class SessionCartService : ISessionCartService
    {
        private readonly IHttpContextAccessor _ctx;
        private const string KEY = "cart_v1";
        public SessionCartService(IHttpContextAccessor ctx) => _ctx = ctx;

        private ISession S => _ctx.HttpContext!.Session;

        public CartDto Get()
        {
            var json = S.GetString(KEY);
            var cart = string.IsNullOrEmpty(json)
                ? new CartDto(0, new List<CartItemDto>(), 0)
                : (JsonSerializer.Deserialize<CartDto>(json) ?? new CartDto(0, new(), 0));

            // tạo bản sao với Subtotal đã tính
            return cart with
            {
                Subtotal = cart.Items.Sum(i => i.PriceAtTime * i.Quantity)
            };
        }

        private void Save(CartDto cart)
        {
            var json = JsonSerializer.Serialize(cart);
            S.SetString(KEY, json);
        }

        public void Add(uint productId, string name, string? imageUrl, decimal price, int qty)
        {
            var cart = Get();
            var exist = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (exist == null)
            {
                var newId = cart.Items.Count == 0 ? 1u : cart.Items.Max(i => i.Id) + 1u;
                cart.Items.Add(new CartItemDto(newId, productId, name, imageUrl, qty, price));
            }
            else
            {
                var idx = cart.Items.FindIndex(i => i.Id == exist.Id);
                cart.Items[idx] = new CartItemDto(exist.Id, exist.ProductId, exist.Name, exist.ImageUrl, exist.Quantity + qty, exist.PriceAtTime);
            }
            Save(cart);
        }

        public void Update(uint itemId, int qty)
        {
            var cart = Get();
            var idx = cart.Items.FindIndex(i => i.Id == itemId);
            if (idx >= 0)
            {
                if (qty <= 0)
                    cart.Items.RemoveAt(idx);
                else
                {
                    var cur = cart.Items[idx];
                    cart.Items[idx] = new CartItemDto(cur.Id, cur.ProductId, cur.Name, cur.ImageUrl, qty, cur.PriceAtTime);
                }
            }
            Save(cart);
        }

        public void Remove(uint itemId)
        {
            var cart = Get();
            cart.Items.RemoveAll(i => i.Id == itemId);
            Save(cart);
        }

        public void Clear() => S.Remove(KEY);
    }
}
