using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoLemon.Api.Shared.Persistence;

namespace NoLemon.Api.Modules.Vehicles;

[ApiController]
[Route("api/vehicles")]
public class VehiclesController(AppDbContext db) : ControllerBase
{
    [Authorize(Roles="Driver")]
    [HttpPost]
    public async Task<ActionResult<VehicleResponse>> Create(
        CreateVehicleRequest request,
        CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        if(userId == null)
        {
            return Unauthorized("You are not authorized");
        }
        var normalizedVin = request.Vin.Trim().ToUpperInvariant();

        if (normalizedVin.Length != 17)
        {
            return BadRequest("VIN must be exactly 17 characters long.");
        }

        var exists = await db.Vehicles.AnyAsync(v => v.Vin == normalizedVin, ct);
        if (exists)
        {
            return Conflict($"Vehicle with VIN '{normalizedVin}' already exists in the system.");
        }

        var vehicle = new Vehicle
        {
            Id = Guid.NewGuid(),
            Vin = normalizedVin,
            Make = request.Make.Trim(),
            Model = request.Model.Trim(),
            Engine = string.IsNullOrWhiteSpace(request.Engine) ? null : request.Engine.Trim(),
            ProductionYear = request.ProductionYear,
            OwnerName = request.OwnerName.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            OwnerUserId = userId.Value
        };

        db.Vehicles.Add(vehicle);
        await db.SaveChangesAsync(ct);

        var response = new VehicleResponse(
            vehicle.Id,
            vehicle.Vin,
            vehicle.Make,
            vehicle.Model,
            vehicle.Engine,
            vehicle.ProductionYear,
            vehicle.OwnerName,
            vehicle.CreatedAtUtc);

        return CreatedAtAction(nameof(GetByVin), new { vin = vehicle.Vin }, response);
    }

    [AllowAnonymous]
    [HttpGet("{vin}")]
    public async Task<ActionResult<VehicleDetailsResponse>> GetByVin(
        string vin,
        CancellationToken ct)
    {
        var normalizedVin = vin.Trim().ToUpperInvariant();

        var vehicle = await db.Vehicles
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Vin == normalizedVin, ct);

        if (vehicle is null)
        {
            return NotFound($"Vehicle with VIN '{normalizedVin}' was not found.");
        }

        var history = await db.RepairJobs
            .AsNoTracking()
            .Where(j => j.VehicleId == vehicle.Id)
            .OrderByDescending(j => j.CreatedAtUtc)
            .Select(j => new VehicleRepairHistoryItem(
                j.Id,
                j.Workshop.Name,
                j.Workshop.City,
                j.Title,
                j.Description,
                j.MileageKm,
                j.EstimatedCost,
                j.Status.ToString(),
                j.CreatedAtUtc,
                j.CompletedAtUtc))
            .ToListAsync(ct);

        var vehicleDto = new VehicleResponse(
            vehicle.Id,
            vehicle.Vin,
            vehicle.Make,
            vehicle.Model,
            vehicle.Engine,
            vehicle.ProductionYear,
            vehicle.OwnerName,
            vehicle.CreatedAtUtc);

        return Ok(new VehicleDetailsResponse(vehicleDto, history));
    }
    [Authorize(Roles = "Driver")]
    [HttpGet("mine")]
    public async Task<ActionResult<List<VehicleResponse>>> GetMineVehicles(CancellationToken ct) {
        var userId = GetCurrentUserId();
        if(userId == null)
        {
            return Unauthorized("You are not authorized");
        }
        var userVehicleList = await db.Vehicles
            .AsNoTracking()
            .Where(v => v.OwnerUserId == userId.Value)
            .OrderByDescending(v => v.CreatedAtUtc)
            .Select(v => new VehicleResponse(
                v.Id,
                v.Vin,
                v.Make,
                v.Model,
                v.Engine,
                v.ProductionYear,
                v.OwnerName,
                v.CreatedAtUtc)).ToListAsync(ct);

        return Ok(userVehicleList);
        
    }


    private Guid? GetCurrentUserId()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier) 
            ?? User.FindFirstValue("sub");

        return Guid.TryParse(userIdValue, out var userId) ? userId : null;
    }
}