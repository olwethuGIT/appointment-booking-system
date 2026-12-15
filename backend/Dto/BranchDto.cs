using System;
using System.ComponentModel.DataAnnotations;
namespace backend.Dto;

public class BranchDto
{
    public string? BranchId { get; set; } 
    [Required]
    public string BranchName { get; set; } = "";
    [Required]
    public string Address { get; set; } = "";
    public string? Description { get; set; }
}
