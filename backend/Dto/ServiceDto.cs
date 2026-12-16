using System;
using System.ComponentModel.DataAnnotations;

namespace backend.Dto;

public class ServiceDto
{
    public string? BranchId { get; set; } 
    [Required]
    public string ServiceName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
