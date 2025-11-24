using Lab08.Models;

namespace Lab08.Repositories.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    // Ejercicio 2
    Task<IEnumerable<Product>> GetProductsByPrice(decimal price);
        
    // Ejercicio 5
    Task<Product> GetMostExpensiveProduct();
        
    // Ejercicio 7
    Task<decimal> GetAverageProductPrice();
        
    // Ejercicio 8
    Task<IEnumerable<Product>> GetProductsWithoutDescription();
}