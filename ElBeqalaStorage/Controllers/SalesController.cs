using ElbeqalaStorage.Models;
using ElBeqalaStorage.Data;
using ElBeqalaStorage.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElBeqalaStorage.Controllers {

    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase {

        private readonly AppDbContext _context;

        public SalesController(AppDbContext context) {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll() {
            var sales = _context.Sales.ToList();
            return Ok(sales);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id) {
            var sales = await _context.Sales.Where(s => s.ProductID == id).ToListAsync();
            if(sales == null || sales .Count == 0) {
                return NotFound("no sales found for this product");
            }
            return Ok(sales);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Sale sale) {
            var item = _context.Inventory.Find(sale.ProductID);
            if (item == null)
                return NotFound("Item not found.");

            if (item.ProductQuantity < sale.QuantitySold)
                return BadRequest("Not enough quantity in stock.");

            item.ProductQuantity -= sale.QuantitySold;
            sale.SaleDate = DateTime.Now;

            _context.Sales.Add(sale);
            _context.SaveChanges();

            return CreatedAtAction(nameof(Get), new { id = sale.SaleID }, sale);
        }

        [HttpPut("{id}")]
        public IActionResult Edit(int id, [FromBody] Sale sale) {
            var existingSale = _context.Sales.Find(id);
            if (existingSale == null)
                return NotFound();

            if (existingSale.QuantitySold != sale.QuantitySold) {
                var item = _context.Inventory.Find(sale.ProductID);
                if (item == null) 
                    return NotFound("Inventory item not found.");

                if (item.ProductQuantity < (sale.QuantitySold - existingSale.QuantitySold))
                    return BadRequest("Not enough quantity in stock.");

                item.ProductQuantity -= sale.QuantitySold - existingSale.QuantitySold;
            }

            existingSale.QuantitySold = sale.QuantitySold;
            existingSale.ProductID = sale.ProductID;

            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) {
            var sale = _context.Sales.Find(id);
            if (sale == null)
                return NotFound();

            var inventoryItem = _context.Inventory.Find(sale.ProductID);
            if (inventoryItem != null)
                inventoryItem.ProductQuantity += sale.QuantitySold;

            _context.Sales.Remove(sale);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
