using System.Text.Json.Serialization;

namespace backend.Entities;

public class Service
{
    public int ServiceId { get; set; }
    public required string ServiceName { get; set; }
    public string? Description { get; set; }
    public required bool IsActive { get; set; }
    [JsonIgnore]
    public List<Appointment> Appointments { get; set; } = [];
}
