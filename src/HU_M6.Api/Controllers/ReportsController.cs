using HU_M6.Application.Interfaces;
using HU_M6.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HU_M6.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly IPdfReportService _pdfReportService;

    public ReportsController(AppDbContext dbContext, IPdfReportService pdfReportService)
    {
        _dbContext = dbContext;
        _pdfReportService = pdfReportService;
    }

    [HttpGet("sales/pdf")]
    public async Task<IActionResult> GetSalesReport(CancellationToken cancellationToken)
    {
        var sales = await _dbContext.Sales
            .Include(x => x.Client)
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.SaleDate)
            .ToListAsync(cancellationToken);

        var pdf = _pdfReportService.CreateSalesReportPdf(sales);
        return File(pdf, "application/pdf", $"sales-report-{DateTime.UtcNow:yyyyMMddHHmm}.pdf");
    }
}
