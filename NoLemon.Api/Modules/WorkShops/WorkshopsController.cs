using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoLemon.Api.Shared.Persistence;

namespace NoLemon.Api.Modules.Workshops;

[ApiController]
[Route("api/workshops")]
public class WorkshopsController(AppDbContext db) : ControllerBase
{
    [Authorize(Roles = "Workshop")]
    [HttpPost]
    public async Task<ActionResult<WorkshopResponse>> Create(
        CreateWorkshopRequest request,
        CancellationToken ct)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null)
        {
            return Unauthorized();
        }

        var workshop = new Workshop
        {
            Id = Guid.NewGuid(),
            OwnerUserId = currentUserId.Value,
            Name = request.Name.Trim(),
            City = request.City.Trim(),
            Address = request.Address.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        db.Workshops.Add(workshop);
        await db.SaveChangesAsync(ct);

        var response = new WorkshopResponse(
            workshop.Id,
            workshop.Name,
            workshop.City,
            workshop.Address,
            workshop.PhoneNumber,
            workshop.CreatedAtUtc,
            IsOwner: true);

        return Created($"/api/workshops/{workshop.Id}", response);
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WorkshopResponse>>> GetAll(
        [FromQuery] string? city,
        CancellationToken ct)
    {
        var query = db.Workshops.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(city))
        {
            var normalizedCity = city.Trim().ToLower();
            query = query.Where(w => w.City.ToLower() == normalizedCity);
        }

        var currentUserId = GetCurrentUserId();
        var workshops = await query
            .OrderBy(w => w.Name)
            .Select(w => new WorkshopResponse(
                w.Id,
                w.Name,
                w.City,
                w.Address,
                w.PhoneNumber,
                w.CreatedAtUtc,
                currentUserId.HasValue && w.OwnerUserId == currentUserId.Value))
            .ToListAsync(ct);

        return Ok(workshops);
    }

    [Authorize(Roles = "Workshop")]
    [HttpPost("{workshopId:guid}/jobs")]
    public async Task<ActionResult<RepairJobResponse>> OpenRepairJob(
        Guid workshopId,
        CreateRepairJobRequest request,
        CancellationToken ct)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null)
        {
            return Unauthorized();
        }

        var workshop = await db.Workshops
            .AsNoTracking()
            .Select(w => new { w.Id, w.OwnerUserId })
            .FirstOrDefaultAsync(w => w.Id == workshopId, ct);

        if (workshop is null)
        {
            return NotFound($"Workshop '{workshopId}' not found.");
        }

        if (workshop.OwnerUserId != currentUserId.Value)
        {
            return Forbid();
        }

        var normalizedVin = request.VehicleVin.Trim().ToUpperInvariant();
        var vehicle = await db.Vehicles
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Vin == normalizedVin, ct);

        if (vehicle is null)
        {
            return NotFound($"Vehicle with VIN '{normalizedVin}' not found. Register the vehicle first.");
        }

        var job = new RepairJob
        {
            Id = Guid.NewGuid(),
            WorkshopId = workshopId,
            VehicleId = vehicle.Id,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            MileageKm = request.MileageKm,
            EstimatedCost = request.EstimatedCost,
            Status = RepairJobStatus.Accepted,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.RepairJobs.Add(job);
        await db.SaveChangesAsync(ct);

        return Created(
            $"/api/workshops/{workshopId}/jobs/{job.Id}",
            new RepairJobResponse(
                job.Id,
                job.WorkshopId,
                job.VehicleId,
                vehicle.Vin,
                job.Title,
                job.Description,
                job.MileageKm,
                job.EstimatedCost,
                job.Status.ToString(),
                job.CreatedAtUtc,
                job.CompletedAtUtc));
    }

    [Authorize(Roles = "Workshop")]
    [HttpPatch("{workshopId:guid}/jobs/{jobId:guid}/status")]
    public async Task<ActionResult<RepairJobResponse>> UpdateJobStatus(
        Guid workshopId,
        Guid jobId,
        UpdateRepairJobStatusRequest request,
        CancellationToken ct)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null)
        {
            return Unauthorized();
        }

        var workshop = await db.Workshops
            .AsNoTracking()
            .Select(w => new { w.Id, w.OwnerUserId })
            .FirstOrDefaultAsync(w => w.Id == workshopId, ct);

        if (workshop is null)
        {
            return NotFound($"Workshop '{workshopId}' not found.");
        }

        if (workshop.OwnerUserId != currentUserId.Value)
        {
            return Forbid();
        }

        var job = await db.RepairJobs
            .Include(j => j.Vehicle)
            .FirstOrDefaultAsync(j => j.Id == jobId && j.WorkshopId == workshopId, ct);

        if (job is null)
        {
            return NotFound("Repair job not found for this workshop.");
        }

        try
        {
            job.ChangeStatus(request.Status);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }

        await db.SaveChangesAsync(ct);

        return Ok(new RepairJobResponse(
            job.Id,
            job.WorkshopId,
            job.VehicleId,
            job.Vehicle.Vin,
            job.Title,
            job.Description,
            job.MileageKm,
            job.EstimatedCost,
            job.Status.ToString(),
            job.CreatedAtUtc,
            job.CompletedAtUtc));
    }


    [Authorize(Roles = "Workshop")]
    [HttpGet("{workshopId:guid}/jobs")]
    public async Task<ActionResult<IReadOnlyList<WorkshopRepairJobItem>>> GetJobs(
    Guid workshopId,
    [FromQuery] RepairJobStatus? status,
    [FromQuery] bool includeCompleted = false,
    CancellationToken ct = default)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null)
        {
            return Unauthorized();
        }

        var workshop = await db.Workshops
            .AsNoTracking()
            .Select(w => new { w.Id, w.OwnerUserId })
            .FirstOrDefaultAsync(w => w.Id == workshopId, ct);

        if (workshop is null)
        {
            return NotFound($"Workshop '{workshopId}' not found.");
        }

        if (workshop.OwnerUserId != currentUserId.Value)
        {
            return Forbid();
        }

        var query = db.RepairJobs
            .AsNoTracking()
            .Where(j => j.WorkshopId == workshopId);

        if (status.HasValue)
        {
            query = query.Where(j => j.Status == status.Value);
        }
        else if (!includeCompleted)
        {
            query = query.Where(j => j.Status != RepairJobStatus.Completed);
        }

        var jobs = await query
            .OrderBy(j => j.Status)
            .ThenByDescending(j => j.CreatedAtUtc)
            .Select(j => new WorkshopRepairJobItem(
                j.Id,
                j.Vehicle.Vin,
                j.Vehicle.Make,
                j.Vehicle.Model,
                j.Vehicle.Engine,
                j.Vehicle.OwnerName,
                j.Title,
                j.Description,
                j.MileageKm,
                j.EstimatedCost,
                j.Status.ToString(),
                j.CreatedAtUtc,
                j.CompletedAtUtc))
            .ToListAsync(ct);

        return Ok(jobs);
    }

    private Guid? GetCurrentUserId()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return Guid.TryParse(userIdValue, out var userId) ? userId : null;
    }

}