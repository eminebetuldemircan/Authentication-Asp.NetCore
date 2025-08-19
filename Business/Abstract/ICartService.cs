public interface ICartService
{
    Task AddToCart(int productId, int userId);
    Task RemoveFromCart(int cartItemId);
    Task<List<CartItem>> GetCartItems(int userId);
}
