using Lab08.DTOs;
using Lab08.Models;
using Lab08.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab08.Repositories.Implementations;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(LinqDbContext context) : base(context)
    {
    }

    // Ejercicio 6: Obtener Todos los Pedidos Realizados Después de una Fecha Específica
    public async Task<IEnumerable<Order>> GetOrdersAfterDate(DateTime date)
    {
        return await _context.Orders
            .Where(o => o.OrderDate > date)
            .ToListAsync();
    }

    // Ejercicio 10: Obtener Todos los Pedidos y sus Detalles
    public async Task<IEnumerable<object>> GetAllOrdersWithDetails()
    {
        return await _context.Orders
            .Include(o => o.Orderdetails)
            .ThenInclude(od => od.Product)
            .Select(o => new {
                o.OrderId,
                o.OrderDate,
                ClientName = o.Client.Name,
                Details = o.Orderdetails.Select(od => new {
                    ProductName = od.Product.Name,
                    od.Quantity
                })
            })
            .ToListAsync();
    }

    // Ejercicio 11: Obtener Todos los Productos Vendidos por un Cliente Específico
    public async Task<IEnumerable<Product>> GetProductsSoldToClient(int clientId)
    {
        return await _context.Orderdetails
            .Where(od => od.Order.ClientId == clientId)
            .Select(od => od.Product)
            .Distinct()
            .ToListAsync();
    }
    // --- Nuevos Métodos (Lab 09) ---
        
        // Consulta 2: Include, ThenInclude y DTO
        public async Task<IEnumerable<OrderDetailsDto>> GetOrdersWithDetailsAsDtoAsync()
        {
            return await _context.Orders
                .Include(order => order.Orderdetails) // Traer los detalles
                .ThenInclude(orderDetail => orderDetail.Product) // De los detalles, traer el producto
                .AsNoTracking()
                .Select(order => new OrderDetailsDto
                {
                    OrderId = order.OrderId,
                    OrderDate = order.OrderDate,
                    Products = order.Orderdetails
                        .Select(od => new ProductDto
                        {
                            ProductName = od.Product.Name,
                            Quantity = od.Quantity,
                            Price = od.Product.Price
                        }).ToList()
                })
                .ToListAsync();
        }

        // Consulta 4: Agrupamiento y Sum
        public async Task<IEnumerable<SalesByClientDto>> GetSalesByClientAsync()
        {
            return await _context.Orders
                .Include(order => order.Orderdetails)
                .ThenInclude(orderDetail => orderDetail.Product)
                .AsNoTracking()
                .GroupBy(order => order.ClientId) // Agrupamos por ID de cliente
                .Select(group => new SalesByClientDto
                {
                    // Buscamos el nombre del cliente. (Esto es una subconsulta)
                    ClientName = _context.Clients
                                   .AsNoTracking() // También usamos AsNoTracking aquí
                                   .FirstOrDefault(c => c.ClientId == group.Key).Name,
                    
                    // Sumamos el total de ventas para el grupo
                    TotalSales = group
                        .SelectMany(order => order.Orderdetails) // Aplanamos todos los detalles del grupo
                        .Sum(detail => detail.Quantity * detail.Product.Price) // Calculamos y sumamos
                })
                .OrderByDescending(s => s.TotalSales) // Ordenamos por ventas
                .ToListAsync();
        }
}