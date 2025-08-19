public class CartManager : ICartService
{
    private readonly ICartRepository _cartRepository;
    public CartManager(ICartRepository cartRepository) => _cartRepository = cartRepository;

    public async Task AddToCart(int productId, int userId)
    {
        await _cartRepository.AddAsync(new CartItem { ProductId = productId, UserId = userId, Quantity = 1 });
    }

    public async Task<List<CartItem>> GetCartItems(int userId)
    {
        return await _cartRepository.GetAll(c => c.UserId == userId, include: c => c.Include(ci => ci.Product));
    }
}