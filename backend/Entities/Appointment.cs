using System.Text.Json.Serialization;

namespace backend.Entities;

public class Appointment
{
    public string AppointmentId { get; set; } = Guid.NewGuid().ToString();
    public required string CustomerId { get; set; }
    [JsonIgnore]
    public Customer Customer { get; set; } = null!;
    public required string BranchId { get; set; }
    [JsonIgnore]
    public Branch Branch { get; set; } = null!;
    public required int ServiceId { get; set; }
    [JsonIgnore]
    public Service Service { get; set; } = null!;
    public string? Comment { get; set; }
    public required DateTime StartAt { get; set; }
    public required DateTime EndAt { get; set; }
    public required DateTime AppointmentDate { get; set; }
    public required int Duration { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
}
