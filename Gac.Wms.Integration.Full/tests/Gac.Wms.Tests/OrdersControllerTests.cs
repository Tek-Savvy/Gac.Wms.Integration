using Gac.Wms.Api.Controllers;
using Gac.Wms.Domain.DTOs;
using Gac.Wms.Domain.Models;
using Gac.Wms.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Gac.Wms.Tests
{
    public class OrdersControllerTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Unique DB per test
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task Create_ShouldReturnBadRequest_WhenDtoIsNull()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            var controller = new OrdersController(db);

            // Act
            var result = await controller.Create(null);

            // Assert
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task Create_ShouldReturnBadRequest_WhenItemIsInvalid()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            var controller = new OrdersController(db);

            var dto = new OrderCreateDto
            {
                OrderId = "O-1001",
                Type = "SO",
                ProcessingDate = DateTime.UtcNow,
                CustomerIdentifier = "CUST-001",
                ShipmentAddress = "Belfast",
                Items = new List<OrderItemDto>
                {
                    new OrderItemDto { ProductCode = "", Quantity = 2 } // invalid product
                }
            };

            // Act
            var result = await controller.Create(dto);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid items.", badRequest.Value);
        }

        [Fact]
        public async Task Create_ShouldReturnCreatedResult_WhenValidOrder()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            var controller = new OrdersController(db);

            var dto = new OrderCreateDto
            {
                OrderId = "O-1002",
                Type = "SO",
                ProcessingDate = DateTime.UtcNow,
                CustomerIdentifier = "CUST-002",
                ShipmentAddress = "Dublin",
                Items = new List<OrderItemDto>
                {
                    new OrderItemDto { ProductCode = "P001", Quantity = 5 }
                }
            };

            // Act
            var result = await controller.Create(dto);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result);
            var order = Assert.IsType<Order>(created.Value);
            Assert.Equal("O-1002", order.OrderId);
            Assert.Single(order.Items);
            Assert.Equal(OrderType.SalesOrder, order.Type);
        }

        [Fact]
        public async Task Get_ShouldReturnNotFound_WhenOrderDoesNotExist()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            var controller = new OrdersController(db);

            // Act
            var result = await controller.Get(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Get_ShouldReturnOrder_WhenExists()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            var order = new Order
            {
                OrderId = "O-2001",
                Type = OrderType.PurchaseOrder,
                ProcessingDate = DateTime.UtcNow,
                CustomerIdentifier = "CUST-003",
                ShipmentAddress = "Galway",
                Items = new List<OrderItem> { new OrderItem { ProductCode = "P002", Quantity = 3 } }
            };
            db.Orders.Add(order);
            await db.SaveChangesAsync();

            var controller = new OrdersController(db);

            // Act
            var result = await controller.Get(order.Id);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var returnedOrder = Assert.IsType<Order>(ok.Value);
            Assert.Equal("O-2001", returnedOrder.OrderId);
            Assert.Single(returnedOrder.Items);
        }
    }
}
