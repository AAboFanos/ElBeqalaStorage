using ElBeqalaStorage.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ElBeqalaStorage.Data;

namespace ElBeqalaStorage.Controllers {

    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase {
        private readonly AppDbContext _context;

        public InventoryController(AppDbContext context) {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
            => Ok(_context.Inventory.ToList());

        [HttpGet("{id}")]
        public IActionResult Get(int id) {
            var item = _context.Inventory.Find(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Inventory inventory) {
            _context.Inventory.Add(inventory);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = inventory.ProductID }, inventory);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Inventory inventory) {
            var item = _context.Inventory.Find(id);
            if (item == null) return NotFound();

            item.ProductName = inventory.ProductName;
            item.ProductQuantity = inventory.ProductQuantity;
            item.UnitPrice = inventory.UnitPrice;
            item.SalePrice = inventory.SalePrice;
            item.LastUpdated = DateTime.Now;
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) {
            var item = _context.Inventory.Find(id);
            if (item == null) return NotFound();

            _context.Inventory.Remove(item);
            _context.SaveChanges();
            return NoContent();
        }

    }

}
