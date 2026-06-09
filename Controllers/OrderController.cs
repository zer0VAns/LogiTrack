using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using LogiTrack.Data;
using LogiTrack.Models;

namespace LogiTrack.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly LogiTrackContext _context;

        public OrderController(LogiTrackContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = _context.Orders
                .Include(o => o.Items)
                .AsNoTracking()
                .ToList();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public IActionResult GetOrderById(int id)
        {
            var order = _context.Orders
                .Include(o => o.Items)
                .AsNoTracking()
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [HttpPost]
        [Authorize(Roles = "Manager")]
        public IActionResult CreateOrder([FromBody] Order newOrder)
        {
            if (newOrder == null || string.IsNullOrEmpty(newOrder.CustomerName))
                return BadRequest("Invalid order data.");

            newOrder.DatePlaced = DateTime.Now;

            _context.Orders.Add(newOrder);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetOrderById), new { id = newOrder.OrderId }, newOrder);
        }

        [HttpPost("{orderId}/items/{itemId}")]
        [Authorize(Roles = "Manager")]
        public IActionResult AddItemToOrder(int orderId, int itemId)
        {
            var order = _context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.OrderId == orderId);

            if (order == null)
                return NotFound("Order not found.");

            var item = _context.InventoryItems.Find(itemId);
            if (item == null)
                return NotFound("Inventory item not found.");

            order.Items.Add(item);
            _context.SaveChanges();

            return Ok(order);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteOrder(int id)
        {
            var order = _context.Orders.Find(id);
            if (order == null)
                return NotFound();

            _context.Orders.Remove(order);
            _context.SaveChanges();

            return NoContent();
        }

        [HttpDelete("{orderId}/items/{itemId}")]
        [Authorize(Roles = "Manager")]
        public IActionResult RemoveItemFromOrder(int orderId, int itemId)
        {
            var order = _context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.OrderId == orderId);

            if (order == null)
                return NotFound("Order not found.");

            var item = order.Items.FirstOrDefault(i => i.ItemId == itemId);
            if (item == null)
                return NotFound("Item not found in this order.");

            order.Items.Remove(item);
            _context.SaveChanges();

            return NoContent();
        }
    }
}