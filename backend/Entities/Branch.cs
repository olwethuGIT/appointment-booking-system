using System.Text.Json.Serialization;

namespace backend.Entities;

public class Branch
{
    public string BranchId { get; set; } = Guid.NewGuid().ToString();
    public required string BranchName { get; set; }
    public required string Address { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    [JsonIgnore]
    public List<Appointment> Appointments { get; set; } = [];
}
