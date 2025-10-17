using Gac.Wms.Api.Controllers;
using Gac.Wms.Domain.Models;
using Gac.Wms.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Gac.Wms.Tests
{
    public class ProductsControllerTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // unique per test
                .Options;
            return new ApplicationDbContext(options);
        }

        private ProductsController GetController(ApplicationDbContext db)
        {
            var logger = new Mock<ILogger<ProductsController>>();
            return new ProductsController(db, logger.Object);
        }

        [Fact]
        public async Task CreateOrUpdate_ShouldReturnBadRequest_WhenModelStateInvalid()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            var controller = GetController(db);
            controller.ModelState.AddModelError("ProductCode", "Required");

            var product = new Product { Title = "Test Product" };

            // Act
            var result = await controller.CreateOrUpdate(product);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }
        [Fact]
        public async Task CreateOrUpdate_ShouldCreateNewProduct_WhenNotExists()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            var controller = GetController(db);

            var product = new Product
            {
                ProductCode = "P001",
                Title = "Protein Powder",
                Description = "High protein supplement",
                WeightKg = 1.2M,
                LengthCm = 20,
                WidthCm = 10,
                HeightCm = 10
            };

            // Act
            var result = await controller.CreateOrUpdate(product);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result);
            var savedProduct = Assert.IsType<Product>(created.Value);
            Assert.Equal("P001", savedProduct.ProductCode);

            // Verify it was actually added to DB
            var fromDb = await db.Products.FirstOrDefaultAsync(p => p.ProductCode == "P001");
            Assert.NotNull(fromDb);
            Assert.Equal("Protein Powder", fromDb.Title);
        }

        [Fact]
        public async Task CreateOrUpdate_ShouldUpdateExistingProduct_WhenExists()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            var existing = new Product
            {
                ProductCode = "P002",
                Title = "Old Product",
                Description = "Old description",
                WeightKg = 1.0M,
                LengthCm = 10,
                WidthCm = 10,
                HeightCm = 10
            };
            db.Products.Add(existing);
            await db.SaveChangesAsync();

            var controller = GetController(db);

            var updated = new Product
            {
                ProductCode = "P002",
                Title = "Updated Product",
                Description = "New description",
                WeightKg = 1.5M,
                LengthCm = 12,
                WidthCm = 12,
                HeightCm = 12
            };

            // Act
            var result = await controller.CreateOrUpdate(updated);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var product = Assert.IsType<Product>(ok.Value);
            Assert.Equal("Updated Product", product.Title);
            Assert.Equal("New description", product.Description);

            // Ensure DB updated
            var fromDb = await db.Products.FirstOrDefaultAsync(p => p.ProductCode == "P002");
            Assert.Equal(1.5M, fromDb.WeightKg);
        }

        [Fact]
        public async Task Get_ShouldReturnNotFound_WhenProductNotExist()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            var controller = GetController(db);

            // Act
            var result = await controller.Get(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Get_ShouldReturnOk_WhenProductExists()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            var p = new Product
            {
                ProductCode = "P003",
                Title = "Whey Protein",
                Description = "Vanilla flavor",
                WeightKg = 2.0M
            };
            db.Products.Add(p);
            await db.SaveChangesAsync();

            var controller = GetController(db);

            // Act
            var result = await controller.Get(p.Id);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsType<Product>(ok.Value);
            Assert.Equal("P003", returned.ProductCode);
        }
    }
}
