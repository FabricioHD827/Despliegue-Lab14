using Lab08.DTOs;
using Lab08.Models;
using Lab08.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab08.Repositories.Implementations;

public class ClientRepository : GenericRepository<Client>, IClientRepository
{
    public ClientRepository(LinqDbContext context) : base(context)
    {
    }

    // Ejercicio 1: Obtener los Clientes que Tienen un Nombre Específico
    public async Task<IEnumerable<Client>> GetClientsByName(string name)
    {
        return await _context.Clients
            .Where(c => c.Name.StartsWith(name))
            .ToListAsync();
    }

    // Ejercicio 9: Obtener el Cliente con Mayor Número de Pedidos
    public async Task<object> GetClientWithMostOrders()
    {
        var result = await _context.Orders
            .GroupBy(o => o.ClientId)
            .Select(g => new {
                ClientId = g.Key,
                OrderCount = g.Count()
            })
            .OrderByDescending(x => x.OrderCount)
            .FirstOrDefaultAsync();

        if (result == null) return null;

        var client = await _context.Clients.FindAsync(result.ClientId);

        return new { Client = client, OrderCount = result.OrderCount };
    }

    // Ejercicio 12: Obtener Todos los Clientes que Han Comprado un Producto Específico
    public async Task<IEnumerable<Client>> GetClientsWhoBoughtProduct(int productId)
    {
        return await _context.Orderdetails
            .Where(od => od.ProductId == productId)
            .Select(od => od.Order.Client)
            .Distinct()
            .ToListAsync();
    }
    // --- Nuevos Métodos (Lab 09) ---

    // Consulta 1: AsNoTracking con DTO
    public async Task<IEnumerable<ClientOrderDto>> GetClientsWithOrdersAsDtoAsync()
    {
        return await _context.Clients
            .AsNoTracking() // Mejor rendimiento sin hacer seguimiento de cambios
            .Select(client => new ClientOrderDto
            {
                ClientName = client.Name,
                Orders = client.Orders
                    .Select(order => new OrderDto
                    {
                        OrderId = order.OrderId,
                        OrderDate = order.OrderDate
                    }).ToList()
            })
            .ToListAsync();
    }

    // Consulta 3: Doble Consulta con Sum
    public async Task<IEnumerable<ClientProductCountDto>> GetClientsWithProductCountAsync()
    {
        return await _context.Clients
            .AsNoTracking()
            .Select(client => new ClientProductCountDto
            {
                ClientName = client.Name,
                TotalProducts = client.Orders
                    .SelectMany(order => order.Orderdetails) // Aplanamos los detalles de todas las órdenes
                    .Sum(detail => detail.Quantity) // Sumamos las cantidades
            })
            .ToListAsync();
    }
}