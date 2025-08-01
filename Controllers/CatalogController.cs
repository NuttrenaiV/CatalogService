using CatalogService.Data;
using CatalogService.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CatalogController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var shipments = await _context.Catalogs.ToListAsync();
            return Ok(shipments);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var shipment = await _context.Catalogs.FindAsync(id);
            if (shipment == null)
            {
                return NotFound();
            }
            return Ok(shipment);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Catalog shippingItem)
        {
            _context.Catalogs.Add(shippingItem);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), shippingItem);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Catalog shippingItem)
        {
            var shipment = await _context.Catalogs.FindAsync(id);
            if (shipment == null) return NotFound();
            shipment.Name = shippingItem.Name;
            shipment.Description = shippingItem.Description;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var shipment = _context.Catalogs.Find(id);
            if (shipment == null) return NotFound();
            _context.Catalogs.Remove(shipment);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
