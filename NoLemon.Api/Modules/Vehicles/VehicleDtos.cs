namespace NoLemon.Api.Modules.Vehicles;

public record CreateVehicleRequest(
    string Vin,
    string Make,
    string Model,
    string? Engine,
    int ProductionYear,
    string OwnerName);

public record VehicleResponse(
    Guid Id,
    string Vin,
    string Make,
    string Model,
    string? Engine,
    int ProductionYear,
    string OwnerName,
    DateTime CreatedAtUtc);

public record VehicleRepairHistoryItem(
    Guid JobId,
    string WorkshopName,
    string WorkshopCity,
    string Title,
    string Description,
    int MileageKm,
    decimal EstimatedCost,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc);

public record VehicleDetailsResponse(
    VehicleResponse Vehicle,
    IReadOnlyList<VehicleRepairHistoryItem> RepairHistory);