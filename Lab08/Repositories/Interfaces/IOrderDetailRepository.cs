using Lab08.Models;

namespace Lab08.Repositories.Interfaces;

public interface IOrderDetailRepository : IGenericRepository<Orderdetail>
{
    Task<IEnumerable<object>> GetProductDetailsInOrder(int orderId);
    Task<int> GetTotalQuantityForOrder(int orderId);
}