namespace WebApplication1.DTOs;
using System.ComponentModel.DataAnnotations;
public class CreateRoomDto
{
    
    [MaxLength(25), Required]
    public string Name { get; set; } = string.Empty;
    [MaxLength(2), Required]
    public string BuildingCode { get; set; } = string.Empty;
    [Required]
    public int Floor { get; set; }
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Capacity has to be more than 0")]
    public int Capacity { get; set; }
    public bool ?HasProjector { get; set; }
    [Required]
    public bool IsActive { get; set; }
}