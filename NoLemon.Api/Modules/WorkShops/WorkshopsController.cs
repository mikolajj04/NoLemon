using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoLemon.Api.Shared.Persistence;

namespace NoLemon.Api.Modules.Workshops;

[ApiController]
[Route("api/workshops")]
public class WorkshopsController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<WorkshopResponse>> Create(
        CreateWorkshopRequest request,
        CancellationToken ct)
    {
        var workshop = new Workshop
        {
            Id = Guid.NewGuid(),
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
            workshop.CreatedAtUtc);

        return Created($"/api/workshops/{workshop.Id}", response);
    }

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

        var workshops = await query
            .OrderBy(w => w.Name)
            .Select(w => new WorkshopResponse(
                w.Id,
                w.Name,
                w.City,
                w.Address,
                w.PhoneNumber,
                w.CreatedAtUtc))
            .ToListAsync(ct);

        return Ok(workshops);
    }

    [HttpPost("{workshopId:guid}/jobs")]
    public async Task<ActionResult<RepairJobResponse>> OpenRepairJob(
        Guid workshopId,
        CreateRepairJobRequest request,
        CancellationToken ct)
    {
        var workshopExists = await db.Workshops.AnyAsync(w => w.Id == workshopId, ct);
        if (!workshopExists)
        {
            return NotFound($"Workshop '{workshopId}' not found.");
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

    [HttpPatch("{workshopId:guid}/jobs/{jobId:guid}/status")]
    public async Task<ActionResult<RepairJobResponse>> UpdateJobStatus(
        Guid workshopId,
        Guid jobId,
        UpdateRepairJobStatusRequest request,
        CancellationToken ct)
    {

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


    [HttpGet("{workshopId:guid}/jobs")]
    public async Task<ActionResult<IReadOnlyList<WorkshopRepairJobItem>>> GetJobs(
    Guid workshopId,
    [FromQuery] RepairJobStatus? status,
    [FromQuery] bool includeCompleted = false,
    CancellationToken ct = default)
    {
        var workshopExists = await db.Workshops.AnyAsync(w => w.Id == workshopId, ct);
        if (!workshopExists)
        {
            return NotFound($"Workshop '{workshopId}' not found.");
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

}