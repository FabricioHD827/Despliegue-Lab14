using Lab08.Core;
using Lab08.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab08.Controllers;

[ApiController]
    [Route("api/[controller]")]
    public class LabController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IReportService _reportService;

        public LabController(IUnitOfWork unitOfWork, IReportService reportService) 
        {
            _unitOfWork = unitOfWork;
            _reportService = reportService; 
        }

        [HttpGet("Exercise1")]
        public async Task<IActionResult> GetClientsByName(string name = "Juan")
        {
            return Ok(await _unitOfWork.Clients.GetClientsByName(name));
        }

        [HttpGet("Exercise2")]
        public async Task<IActionResult> GetProductsByPrice(decimal price = 20)
        {
            return Ok(await _unitOfWork.Products.GetProductsByPrice(price));
        }

        [HttpGet("Exercise3")]
        public async Task<IActionResult> GetProductDetailsInOrder(int orderId = 1)
        {
            return Ok(await _unitOfWork.OrderDetails.GetProductDetailsInOrder(orderId));
        }

        [HttpGet("Exercise4")]
        public async Task<IActionResult> GetTotalQuantityForOrder(int orderId = 1)
        {
            return Ok(await _unitOfWork.OrderDetails.GetTotalQuantityForOrder(orderId));
        }

        [HttpGet("Exercise5")]
        public async Task<IActionResult> GetMostExpensiveProduct()
        {
            return Ok(await _unitOfWork.Products.GetMostExpensiveProduct());
        }

        [HttpGet("Exercise6")]
        public async Task<IActionResult> GetOrdersAfterDate(string date = "2025-05-01")
        {
            if (DateTime.TryParse(date, out DateTime parsedDate))
            {
                return Ok(await _unitOfWork.Orders.GetOrdersAfterDate(parsedDate));
            }
            return BadRequest("Formato de fecha inválido. Usa YYYY-MM-DD.");
        }

        [HttpGet("Exercise7")]
        public async Task<IActionResult> GetAverageProductPrice()
        {
            return Ok(await _unitOfWork.Products.GetAverageProductPrice());
        }

        [HttpGet("Exercise8")]
        public async Task<IActionResult> GetProductsWithoutDescription()
        {
            return Ok(await _unitOfWork.Products.GetProductsWithoutDescription());
        }

        [HttpGet("Exercise9")]
        public async Task<IActionResult> GetClientWithMostOrders()
        {
            return Ok(await _unitOfWork.Clients.GetClientWithMostOrders());
        }
        
        [HttpGet("Exercise10")]
        public async Task<IActionResult> GetAllOrdersWithDetails()
        {
            return Ok(await _unitOfWork.Orders.GetAllOrdersWithDetails());
        }

        [HttpGet("Exercise11")]
        public async Task<IActionResult> GetProductsSoldToClient(int clientId = 1)
        {
            return Ok(await _unitOfWork.Orders.GetProductsSoldToClient(clientId));
        }

        [HttpGet("Exercise12")]
        public async Task<IActionResult> GetClientsWhoBoughtProduct(int productId = 2)
        {
            return Ok(await _unitOfWork.Clients.GetClientsWhoBoughtProduct(productId));
        }
        // --- Nuevos Endpoints (Lab 09) ---

        [HttpGet("Lab09/Query1/ClientsWithOrdersDto")]
        public async Task<IActionResult> GetClientsWithOrdersDto()
        {
            return Ok(await _unitOfWork.Clients.GetClientsWithOrdersAsDtoAsync());
        }

        [HttpGet("Lab09/Query2/OrdersWithDetailsDto")]
        public async Task<IActionResult> GetOrdersWithDetailsDto()
        {
            return Ok(await _unitOfWork.Orders.GetOrdersWithDetailsAsDtoAsync());
        }

        [HttpGet("Lab09/Query3/ClientsWithProductCount")]
        public async Task<IActionResult> GetClientsWithProductCount()
        {
            return Ok(await _unitOfWork.Clients.GetClientsWithProductCountAsync());
        }

        [HttpGet("Lab09/Query4/SalesByClient")]
        public async Task<IActionResult> GetSalesByClient()
        {
            return Ok(await _unitOfWork.Orders.GetSalesByClientAsync());
        }
        
        //Lab13
        // +++ ENDPOINT PARA REPORTE 1 (CLIENTES) +++
        [HttpGet("reports/clients")]
        public async Task<IActionResult> GetClientsReport()
        {
            // 1. Obtener datos (Patrón Repositorio / UoW)
            var clients = await _unitOfWork.Clients.GetAllAsync();
                
            // 2. Generar Excel (Servicio de Reportes)
            var excelBytes = _reportService.GenerateClientsReport(clients);
                
            // 3. Devolver el archivo
            string fileName = $"Reporte_Clientes_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(excelBytes, 
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                fileName);
        }
            
        // +++ ENDPOINT PARA REPORTE 2 (PRODUCTOS) +++
        [HttpGet("reports/products")]
        public async Task<IActionResult> GetProductsReport()
        {
            // 1. Obtener datos
            var products = await _unitOfWork.Products.GetAllAsync();
                
            // 2. Generar Excel
            var excelBytes = _reportService.GenerateProductsReport(products);
                
            // 3. Devolver el archivo
            string fileName = $"Reporte_Productos_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(excelBytes, 
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                fileName);
        }
    }