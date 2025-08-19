using Core.Entities.Abstract;
using Core.Entities.Concrete.Auth;

public class CartItem : IEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int Quantity { get; set; } = 1;
}