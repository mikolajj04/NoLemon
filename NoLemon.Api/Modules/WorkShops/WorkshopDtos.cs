namespace NoLemon.Api.Modules.Workshops
{
    public record CreateWorkshopRequest(
        string Name,
        string City,
        string Address,
        string PhoneNumber);

    public record WorkshopResponse(
        Guid Id,
        string Name,
        string City,
        string Address,
        string PhoneNumber,
        DateTime CreatedAtUtc,
        bool IsOwner);

    public record CreateRepairJobRequest(
        string VehicleVin,
        string Title,
        string Description,
        int MileageKm,
        decimal EstimatedCost);

    public record UpdateRepairJobStatusRequest(
    RepairJobStatus Status);

    public record RepairJobResponse(
    Guid Id,
    Guid WorkshopId,
    Guid VehicleId,
    string VehicleVin,
    string Title,
    string Description,
    int MileageKm,
    decimal EstimatedCost,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc);


    public record WorkshopRepairJobItem(
    Guid JobId,
    string VehicleVin,
    string VehicleMake,
    string VehicleModel,
    string? VehicleEngine,
    string OwnerName,
    string Title,
    string Description,
    int MileageKm,
    decimal EstimatedCost,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc);
}


