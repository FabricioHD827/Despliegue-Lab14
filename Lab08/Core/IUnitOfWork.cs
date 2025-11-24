using Lab08.Repositories.Interfaces;

namespace Lab08.Core;

public interface IUnitOfWork : IDisposable
{
    IClientRepository Clients { get; }
    IProductRepository Products { get; }
    IOrderRepository Orders { get; }
    IOrderDetailRepository OrderDetails { get; }
    Task<int> CompleteAsync();
}