using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using LogiTrack.Data;
using LogiTrack.Models;

namespace LogiTrack.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventoryController : ControllerBase
    {
        private readonly LogiTrackContext _context;
        private readonly IMemoryCache _cache;
        private const string InventoryCacheKey = "InventoryList";

        public InventoryController(LogiTrackContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        [HttpGet]
        public IActionResult GetAllItems()
        {
            if (!_cache.TryGetValue(InventoryCacheKey, out List<InventoryItem>? items) || items == null)
            {
                items = _context.InventoryItems
                    .AsNoTracking()
                    .ToList();

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

                _cache.Set(InventoryCacheKey, items, cacheOptions);
            }

            return Ok(items);
        }

        [HttpPost]
        [Authorize(Roles = "Manager")]
        public IActionResult AddItem([FromBody] InventoryItem newItem)
        {
            if (newItem == null || string.IsNullOrEmpty(newItem.Name))
                return BadRequest("Invalid inventory item data.");

            _context.InventoryItems.Add(newItem);
            _context.SaveChanges();
            _cache.Remove(InventoryCacheKey);
            return CreatedAtAction(nameof(GetAllItems), new { id = newItem.ItemId }, newItem);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteItem(int id)
        {
            var item = _context.InventoryItems.Find(id);
            if (item == null)
                return NotFound();

            _context.InventoryItems.Remove(item);
            _context.SaveChanges();
            _cache.Remove(InventoryCacheKey);
            return NoContent();
        }
    }
}