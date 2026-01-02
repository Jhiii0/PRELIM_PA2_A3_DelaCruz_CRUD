using Microsoft.AspNetCore.Mvc;
using WishlistApi.Models;

namespace WishlistApi.Controllers
{
    [Route("api/[controller]")] 
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private static List<WishlistItem> _wishlist = new List<WishlistItem>
        {
            new WishlistItem { Id = 1, Gift = "Gaming Laptop", Like = true },
            new WishlistItem { Id = 2, Gift = "Socks", Like = false }
        };

        private static int _nextId = 3;

        [HttpPost]
        public IActionResult Create([FromBody] WishlistItem newItem)
        {
            if (string.IsNullOrWhiteSpace(newItem.Gift))
            {
                return BadRequest("Gift name is required.");
            }

            newItem.Id = _nextId++;

            _wishlist.Add(newItem);

            return CreatedAtAction(nameof(GetById), new { id = newItem.Id }, newItem);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_wishlist);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = _wishlist.FirstOrDefault(w => w.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] WishlistItem updatedItem)
        {
            var existingItem = _wishlist.FirstOrDefault(w => w.Id == id);

            if (existingItem == null)
            {
                return NotFound($"Item with ID {id} not found.");
            }

            if (string.IsNullOrWhiteSpace(updatedItem.Gift))
            {
                return BadRequest("Gift name cannot be empty.");
            }

            existingItem.Gift = updatedItem.Gift;
            existingItem.Like = updatedItem.Like;

            return Ok(existingItem);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = _wishlist.FirstOrDefault(w => w.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            _wishlist.Remove(item);

            return Ok(new { message = "Item deleted successfully" });
        }
    }
}