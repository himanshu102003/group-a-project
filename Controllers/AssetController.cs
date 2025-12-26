using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AssetFlow.Auth.Data;

[ApiController]
[Route("api/assets")]
public class AssetsController : ControllerBase
{
    private readonly UserDbContext _context;

    public AssetsController(UserDbContext context)
    {
        _context = context;
    }

    // GET: api/assets
    [HttpGet]
   // remove if you want public
    public async Task<IActionResult> GetAssets()
    {
        var assets = await _context.Assets.ToListAsync();
        return Ok(assets);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAssetDetails(int id)
    {
        var asset = await _context.Assets
            .Include(a => a.TechnicalSpecification)
            .Include(a => a.Assignment)
            .Include(a => a.Movements)
            .Include(a => a.MaintenanceHistory)
            .ToListAsync(); ;

        if (asset == null)
            return NotFound();

        return Ok(asset);
    }

}
