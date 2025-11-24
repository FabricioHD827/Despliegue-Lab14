using Lab08.Models;
using Lab08.Repositories.Implementations;
using Lab08.Repositories.Interfaces;

namespace Lab08.Core;

public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly LinqDbContext _context;
    public IClientRepository Clients { get; private set; }
    public IProductRepository Products { get; private set; }
    public IOrderRepository Orders { get; private set; }
    public IOrderDetailRepository OrderDetails { get; private set; }

    public UnitOfWork(LinqDbContext context)
    {
        _context = context;
        Clients = new ClientRepository(_context);
        Products = new ProductRepository(_context);
        Orders = new OrderRepository(_context);
        OrderDetails = new OrderDetailRepository(_context);
    }

    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}