namespace HU_M6.Application.DTOs;

public class SaleItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class SaleCreateRequest
{
    public int ClientId { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public List<SaleItemRequest> Items { get; set; } = new();
}

public class SaleItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class SaleDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public decimal Total { get; set; }
    public List<SaleItemDto> Items { get; set; } = new();
}
