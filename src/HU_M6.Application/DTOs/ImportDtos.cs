namespace HU_M6.Application.DTOs;

public class ImportResultDto
{
    public int ImportedProducts { get; set; }
    public int ImportedClients { get; set; }
    public int ImportedSales { get; set; }
    public int ErrorCount { get; set; }
    public List<string> Errors { get; set; } = new();
}
