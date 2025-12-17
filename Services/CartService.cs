using HandMadeMarket.Models;
using System.Text.Json;

namespace HandMadeMarket.Services
{
    public class CartService : ICartService
    {
        private readonly IProductService _productService;

        public CartService(IProductService productService)
        {
            _productService = productService;
        }

        public Cart GetCart(ISession session)
        {
            var cartJson = session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson))
                return new Cart();

            var cart = JsonSerializer.Deserialize<Cart>(cartJson) ?? new Cart();

            // Load product details
            foreach (var item in cart.Items)
            {
                item.Product = _productService.GetProductById(item.ProductId);
            }

            return cart;
        }

        public void AddToCart(ISession session, int productId, int quantity = 1)
        {
            var cart = GetCart(session);
            var existingItem = cart.Items.FirstOrDefault(item => item.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItem { ProductId = productId, Quantity = quantity });
            }

            SaveCart(session, cart);
        }

        public void RemoveFromCart(ISession session, int productId)
        {
            var cart = GetCart(session);
            cart.Items.RemoveAll(item => item.ProductId == productId);
            SaveCart(session, cart);
        }

        public void ClearCart(ISession session)
        {
            session.Remove("Cart");
        }

        private void SaveCart(ISession session, Cart cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            session.SetString("Cart", cartJson);
        }
    }
}