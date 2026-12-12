namespace Hanishelf.Entities.Models
{
    public class Warehouse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    } 
}