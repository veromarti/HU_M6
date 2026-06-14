using HU_M6.Domain.Common;

namespace HU_M6.Domain.Entities;

public class ImportLog : EntityBase
{
    public string FileName { get; set; } = string.Empty;
    public DateTime ImportedAt { get; set; } = DateTime.UtcNow;
    public int ImportedProducts { get; set; }
    public int ImportedClients { get; set; }
    public int ImportedSales { get; set; }
    public int ErrorCount { get; set; }
    public string Details { get; set; } = string.Empty;
}
