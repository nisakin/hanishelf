namespace Hanishelf.Entities.Models
{
    public class StockMovement
    {
     public int Id { get; set; }
     public int ProductId { get; set; }
     public Product Product { get; set; } = null!;
     public int WarehouseId { get; set; }
     public Warehouse Warehouse { get; set; } = null!;
     public string MovementType { get; set; } = string.Empty; // in,out or transfer
     public int Quantity { get; set; }
     public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}