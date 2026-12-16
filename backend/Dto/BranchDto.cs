using System;
using System.ComponentModel.DataAnnotations;
namespace backend.Dto;

public class BranchDto
{
    public string? BranchId { get; set; } 
    [Required]
    public string BranchName { get; set; } = string.Empty;
    [Required]
    public string Address { get; set; } = string.Empty;
    public string? Description { get; set; }
}
