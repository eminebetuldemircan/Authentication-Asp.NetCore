using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartController(ICartService cartService, IHttpContextAccessor httpContextAccessor)
    {
        _cartService = cartService;
        _httpContextAccessor = httpContextAccessor;
    }

    private int GetUserId() => int.Parse(_httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value);

    [HttpPost("add")]
    public async Task<IActionResult> AddToCart(int productId)
    {
        await _cartService.AddToCart(productId, GetUserId());
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var cartItems = await _cartService.GetCartItems(GetUserId());
        return Ok(cartItems);
    }
}