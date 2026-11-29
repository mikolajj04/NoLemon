namespace NoLemon.Api.Modules.WorkShops;

public class Workshop
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public ICollection<RepairJob> RepairJobs { get; set; } = [];

}

