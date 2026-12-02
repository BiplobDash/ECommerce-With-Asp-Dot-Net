using ECommerce.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Description = "High Performance Laptop",
                    Price = 1200.00m,
                    Stock = 10,
                },
                new Product
                {
                    Id = 2,
                    Name = "Mobile",
                    Description = "High Performance Mobile",
                    Price = 800.00m,
                    Stock = 12,
                },
                new Product
                {
                    Id = 3,
                    Name = "Keybord",
                    Description = "High Performance Keyboard",
                    Price = 1000.00m,
                    Stock = 15,
                }

            };

            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Description = "High Performance Laptop",
                    Price = 1200.00m,
                    Stock = 10,
                },
                new Product
                {
                    Id = 2,
                    Name = "Mobile",
                    Description = "High Performance Mobile",
                    Price = 800.00m,
                    Stock = 12,
                },
                new Product
                {
                    Id = 3,
                    Name = "Keybord",
                    Description = "High Performance Keyboard",
                    Price = 1000.00m,
                    Stock = 15,
                }

            };

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpPost]
        public IActionResult CreateProduct([FromBody] Product product)
        {
            if (product == null)
            {
                return BadRequest();
            }

            product.Id = new Random().Next(1000, 9999);
            product.CreatedAt = DateTime.UtcNow;

            return CreatedAtAction(
                    nameof(GetProductById),
                    new
                    {
                        id = product.Id,
                    },
                    product
                );
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, [FromBody] Product product)
        {
            if (product == null)
            {
                return BadRequest();
            }

            var products = new List<Product>
            {
                new Product {
                    Id = 1, Name = "Laptop",
                    Description = "High Performance Pc.",
                    Price = 1200.00m, Stock = 22,
                    CreatedAt = DateTime.UtcNow,
                },
                new Product {
                    Id = 2, Name = "Mobile",
                    Description = "High Performance Android.",
                    Price = 45000.00m, Stock = 19,
                    CreatedAt = DateTime.UtcNow,
                }
            };

            var existingProduct = products.FirstOrDefault(p => p.Id == id);
            if(existingProduct == null)
            {
                return NotFound();
            }

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;

            return Ok(existingProduct);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var products = new List<Product>
            {
                new Product {
                    Id = 1, Name = "Laptop",
                    Description = "High Performance Pc.",
                    Price = 1200.00m, Stock = 22,
                    CreatedAt = DateTime.UtcNow,
                },
                new Product {
                    Id = 2, Name = "Mobile",
                    Description = "High Performance Android.",
                    Price = 45000.00m, Stock = 19,
                    CreatedAt = DateTime.UtcNow,
                }
            };

            var product = products.FirstOrDefault(p => p.Id == id);
            if(product == null)
            { 
                return NotFound(); 
            }
            products.Remove(product);

            return NoContent();
        }
    }
}
