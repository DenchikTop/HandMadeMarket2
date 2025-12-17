using HandMadeMarket.Models;

namespace HandMadeMarket.Services
{
    public interface ICartService
    {
        Cart GetCart(ISession session);
        void AddToCart(ISession session, int productId, int quantity = 1);
        void RemoveFromCart(ISession session, int productId);
        void ClearCart(ISession session);
    }
}