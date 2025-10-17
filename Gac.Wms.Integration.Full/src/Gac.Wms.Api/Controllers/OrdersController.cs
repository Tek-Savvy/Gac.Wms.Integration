
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gac.Wms.Infrastructure.Data;
using Gac.Wms.Domain.DTOs;
using Gac.Wms.Domain.Models;

namespace Gac.Wms.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public OrdersController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderCreateDto dto)
        {
            if (dto == null) return BadRequest();

            var order = new Order
            {
                OrderId = dto.OrderId,
                Type = dto.Type?.ToUpper() == "SO" ? OrderType.SalesOrder : OrderType.PurchaseOrder,
                ProcessingDate = dto.ProcessingDate,
                CustomerIdentifier = dto.CustomerIdentifier,
                ShipmentAddress = dto.ShipmentAddress
            };

            foreach (var it in dto.Items)
            {
                if (string.IsNullOrWhiteSpace(it.ProductCode) || it.Quantity <= 0)
                    return BadRequest("Invalid items.");
                order.Items.Add(new OrderItem { ProductCode = it.ProductCode, Quantity = it.Quantity });
            }

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var o = await _db.Orders.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
            if (o == null) return NotFound();
            return Ok(o);
        }
    }
}
