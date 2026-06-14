using HU_M6.Domain.Common;

namespace HU_M6.Domain.Entities;

public class Sale : EntityBase
{
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public decimal Total { get; set; }
    public List<SaleItem> Items { get; set; } = new();
}
