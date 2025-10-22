using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using System;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;

    }

    // Add multiple products
    [HttpPost]
    public async Task<IActionResult> CreateProducts([FromBody] List<Product> products)
    {
        if (products == null || products.Count == 0)
        {
            return BadRequest("No products received.");
        }

        await _context.Products.AddRangeAsync(products);
        await _context.SaveChangesAsync();

        return Ok($"{products.Count} products have been added.");
    }

    // Get all products
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAll()
    {
        var products = await _context.Products.ToListAsync();
        return Ok(products);
    }

    // GET: api/products/{id} -> Get a product by ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound($"No product found with ID {id}");
        }
        return Ok(product);
    }


    // Delete a product by ID
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound($"Product with ID {id} not found.");
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return Ok($"Product with ID {id} deleted successfully.");
    }


}





//// using Microsoft.AspNetCore.Mvc;
//// using System.Collections.Generic;

//// [ApiController]
//// [Route("api/products")]
//// public class ProductsController : ControllerBase
//// {
////     private static readonly List<Product> Products = new()
////     {
////         new Product { Id = 1, Name = "T-shirt", Description = "Cotton T-shirt", Price = 19.99M, ImageUrl = "https://localhost:3000/Images/Tshirt.avif" },
////         new Product { Id = 2, Name = "Jeans", Description = "Denim Jeans", Price = 49.99M, ImageUrl = "https://localhost:5000/Images/Jeans.jpg" },
////         new Product { Id = 3, Name = "Sneakers", Description = "Running Shoes", Price = 89.99M, ImageUrl = "https://localhost:5000/Images/white-sneaker.webp" }
////     };



////     [HttpGet]
////     public ActionResult<List<Product>> Get() => Ok(Products);
//// }

//// public class Product
//// {
////     public int Id { get; set; }
////     public string Name { get; set; }
////     public string Description { get; set; }
////     public decimal Price { get; set; }
////     public string ImageUrl { get; set; }
//// }

//using Microsoft.AspNetCore.Mvc;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text.Json;
//using Microsoft.AspNetCore.Hosting;

//[ApiController]
//[Route("api/products")]
//public class ProductsController : ControllerBase
//{
//    private readonly IWebHostEnvironment _env;

//    public ProductsController(IWebHostEnvironment env)
//    {
//        _env = env;
//    }

//    private List<Product> LoadProducts()
//    {
//        var filePath = Path.Combine(_env.ContentRootPath, "Data", "products.json");

//        if (!System.IO.File.Exists(filePath))
//        {
//            return new List<Product>();
//        }

//        var json = System.IO.File.ReadAllText(filePath);
//        var products = JsonSerializer.Deserialize<List<Product>>(json, new JsonSerializerOptions
//        {
//            PropertyNameCaseInsensitive = true
//        });

//        return products ?? new List<Product>();
//    }

//    [HttpGet]
//    public ActionResult<List<Product>> Get() => Ok(LoadProducts());
//}
