using Lab08.Models;
using Lab08.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab08.Repositories.Implementations;

public class OrderDetailRepository : GenericRepository<Orderdetail>, IOrderDetailRepository
{
    public OrderDetailRepository(LinqDbContext context) : base(context)
    {
    }

    // Ejercicio 3: Obtener el Detalle de los Productos en una Orden
    public async Task<IEnumerable<object>> GetProductDetailsInOrder(int orderId)
    {
        return await _context.Orderdetails
            .Include(od => od.Product)
            .Where(od => od.OrderId == orderId)
            .Select(od => new {
                ProductName = od.Product.Name,
                od.Quantity,
                ProductPrice = od.Product.Price
            })
            .ToListAsync();
    }

    // Ejercicio 4: Obtener la Cantidad Total de Productos por Orden
    public async Task<int> GetTotalQuantityForOrder(int orderId)
    {
        return await _context.Orderdetails
            .Where(od => od.OrderId == orderId)
            .SumAsync(od => od.Quantity);
    }
}