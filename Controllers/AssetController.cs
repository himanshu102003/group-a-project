using AssetFlow.Auth.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class AssetsController : ControllerBase
{
    private readonly UserDbContext _context;
    public AssetsController(UserDbContext context) => _context = context;

    [HttpGet]
    [Authorize(Policy = "AdminOrTech")]
    public async Task<IActionResult> GetAssets() =>
        Ok(await _context.Assets.ToListAsync());

    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOrTech")]
    public async Task<IActionResult> UpdateAsset(int id, [FromBody] Asset updatedAsset)
    {
        var asset = await _context.Assets.FindAsync(id);
        if (asset == null) return NotFound();

        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (role == "Admin")
        {
            // Admin updates ALL fields
            _context.Entry(asset).CurrentValues.SetValues(updatedAsset);
        }
        else if (role == "Technician")
        {
            // Tech limited fields
            asset.DasId = updatedAsset.DasId;
            asset.UserName = updatedAsset.UserName;
            asset.AssetsLocation = updatedAsset.AssetsLocation;
            asset.LaptopCategory = updatedAsset.LaptopCategory;
            asset.AssignmentDate = updatedAsset.AssignmentDate;
            asset.InstallStatus = updatedAsset.InstallStatus;
            asset.AssetsStatus = updatedAsset.AssetsStatus;
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteAsset(int id)
    {
        var asset = await _context.Assets.FindAsync(id);
        if (asset == null) return NotFound();

        _context.Assets.Remove(asset);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
