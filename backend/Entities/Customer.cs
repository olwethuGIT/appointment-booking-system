using System.Text.Json.Serialization;

namespace backend.Entities;

public class Customer
{
    public string CustomerId { get; set; } = Guid.NewGuid().ToString();
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Email { get; set; }
    public string? ContactNumber { get; set; }
    [JsonIgnore]
    public List<Appointment> Appointments { get; set; } = [];
}
