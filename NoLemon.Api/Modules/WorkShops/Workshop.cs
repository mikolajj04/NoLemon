using NoLemon.Api.Modules.Auth;

namespace NoLemon.Api.Modules.Workshops;

public class Workshop
{
    public Guid Id { get; set; }
    public Guid OwnerUserId { get; set; }
    public User OwnerUser { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public ICollection<RepairJob> RepairJobs { get; set; } = [];

}

