using NoLemon.Api.Modules.Auth;

namespace NoLemon.Api.Modules.Vehicles
{
    public class Vehicle
    {
        public Guid Id { get; set; }
        public string Vin { get; set; } = string.Empty;
        public string Make { get; set; }= string.Empty;
        public string Model { get; set; } = string.Empty;
        public string? Engine { get; set; }
        public int ProductionYear { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
        public Guid OwnerUserId { get; set; }
        public User OwnerUser { get; set; } = null!;



    }
}
