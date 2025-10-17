
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gac.Wms.Infrastructure.Data;
using Gac.Wms.Domain.Models;

namespace Gac.Wms.Api.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ApplicationDbContext db, ILogger<ProductsController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate([FromBody] Product dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _db.Products.FirstOrDefaultAsync(p => p.ProductCode == dto.ProductCode);
            if (existing != null)
            {
                existing.Title = dto.Title;
                existing.Description = dto.Description;
                existing.WeightKg = dto.WeightKg;
                existing.LengthCm = dto.LengthCm;
                existing.WidthCm = dto.WidthCm;
                existing.HeightCm = dto.HeightCm;
                await _db.SaveChangesAsync();
                return Ok(existing);
            }

            _db.Products.Add(dto);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();
            return Ok(p);
        }
    }
}
