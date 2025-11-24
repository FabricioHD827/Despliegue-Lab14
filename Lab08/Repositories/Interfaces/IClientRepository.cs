using Lab08.DTOs;
using Lab08.Models;

namespace Lab08.Repositories.Interfaces;

public interface IClientRepository : IGenericRepository<Client>
{
    // Métodos existentes (Lab 08)
    Task<IEnumerable<Client>> GetClientsByName(string name);
    Task<object> GetClientWithMostOrders();
    Task<IEnumerable<Client>> GetClientsWhoBoughtProduct(int productId);
        
    // --- Nuevos Métodos (Lab 09) ---
        
    // Consulta 1: AsNoTracking con DTO
    Task<IEnumerable<ClientOrderDto>> GetClientsWithOrdersAsDtoAsync();

    // Consulta 3: Doble Consulta con Sum
    Task<IEnumerable<ClientProductCountDto>> GetClientsWithProductCountAsync();
}