namespace Hanishelf.Entities.Models
{
    public class WarehouseStock
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; } = null!;
        public int ProductId { get; set; } 
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    } 
}