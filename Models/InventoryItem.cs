namespace LogiTrack.Models
{
    public class InventoryItem
    {
        public int ItemId { get; set; }
        public required string Name { get; set; }
        public int Quantity { get; set; }
        public required string Location { get; set; }
        public int? OrderId { get; set; } 
    }
}