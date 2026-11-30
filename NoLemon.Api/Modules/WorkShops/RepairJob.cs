using NoLemon.Api.Modules.Vehicles;

namespace NoLemon.Api.Modules.Workshops
{
    public class RepairJob
    {
        public Guid Id { get; set; }
        public Guid WorkshopId { get; set; }
        public Workshop Workshop { get; set; } = null!;

        public Guid VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int MileageKm { get; set; }
        public decimal EstimatedCost { get; set; }
        public RepairJobStatus Status { get; set; } = RepairJobStatus.Accepted;

        public DateTime CreatedAtUtc { get; set; }
        public DateTime? CompletedAtUtc { get; set; }

        public void ChangeStatus(RepairJobStatus newStatus)
        {
            if(Status == RepairJobStatus.Completed)
            {
                throw new InvalidOperationException("Cannot change status of an already completed repair job.");
            }
            Status = newStatus;
            if(newStatus == RepairJobStatus.Completed)
            {
                CompletedAtUtc = DateTime.UtcNow;
            }
        }

    }
}
