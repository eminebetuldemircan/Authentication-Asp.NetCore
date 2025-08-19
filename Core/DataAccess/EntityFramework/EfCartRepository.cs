using System;

public class EfCartRepository : EfEntityRepositoryBase<CartItem, AppDbContext>, ICartRepository
{
    public EfCartRepository(AppDbContext context) : base(context) { }
}