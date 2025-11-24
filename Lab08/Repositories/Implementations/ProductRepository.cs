using Lab08.Models;
using Lab08.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab08.Repositories.Implementations;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(LinqDbContext context) : base(context)
    {
    }

    // Ejercicio 2: Obtener los Productos con Precio Mayor a un Valor Específico
    public async Task<IEnumerable<Product>> GetProductsByPrice(decimal price)
    {
        return await _context.Products
            .Where(p => p.Price > price)
            .ToListAsync();
    }

    // Ejercicio 5: Obtener el Producto Más Caro
    public async Task<Product> GetMostExpensiveProduct()
    {
        return await _context.Products
            .OrderByDescending(p => p.Price)
            .FirstOrDefaultAsync();
    }

    // Ejercicio 7: Obtener el Promedio de Precio de los Productos
    public async Task<decimal> GetAverageProductPrice()
    {
        return await _context.Products.AverageAsync(p => p.Price);
    }

    // Ejercicio 8: Obtener Todos los Productos que No Tienen Descripción
    public async Task<IEnumerable<Product>> GetProductsWithoutDescription()
    {
        return await _context.Products
            .Where(p => string.IsNullOrEmpty(p.Description))
            .ToListAsync();
    }
}