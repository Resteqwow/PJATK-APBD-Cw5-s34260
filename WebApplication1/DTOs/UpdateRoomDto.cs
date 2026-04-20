namespace WebApplication1.DTOs;

using System.ComponentModel.DataAnnotations;
public class UpdateRoomDto
{
     
    [MaxLength(25)]
    public string? Name { get; set; } = string.Empty;
    [MaxLength(2)]
    public string? BuildingCode { get; set; } = string.Empty;
    public int ?Floor { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Capacity has to be more than 0")]
    public int ?Capacity { get; set; }
    public bool ?HasProjector { get; set; }
    public bool ?IsActive { get; set; }
}