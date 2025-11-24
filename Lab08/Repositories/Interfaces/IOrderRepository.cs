using Lab08.DTOs;
using Lab08.Models;

namespace Lab08.Repositories.Interfaces;

public interface IOrderRepository : IGenericRepository<Order>
{
    // Métodos existentes (Lab 08)
    Task<IEnumerable<Order>> GetOrdersAfterDate(DateTime date);
    Task<IEnumerable<object>> GetAllOrdersWithDetails();
    Task<IEnumerable<Product>> GetProductsSoldToClient(int clientId);
        
    // --- Nuevos Métodos (Lab 09) ---
        
    // Consulta 2: Include, ThenInclude y DTO
    Task<IEnumerable<OrderDetailsDto>> GetOrdersWithDetailsAsDtoAsync();
        
    // Consulta 4: Agrupamiento y Sum
    Task<IEnumerable<SalesByClientDto>> GetSalesByClientAsync();
}