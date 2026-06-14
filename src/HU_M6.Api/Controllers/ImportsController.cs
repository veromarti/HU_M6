using HU_M6.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HU_M6.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ImportsController : ControllerBase
{
    private readonly IImportService _importService;

    public ImportsController(IImportService importService)
    {
        _importService = importService;
    }

    [HttpPost("excel")]
    [RequestSizeLimit(10_000_000)]
    public async Task<IActionResult> ImportExcel([FromForm] IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new { message = "Please select an Excel file." });
        }

        await using var stream = file.OpenReadStream();
        var result = await _importService.ImportExcelAsync(stream, file.FileName, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(new { message = result.Message });
    }
}
