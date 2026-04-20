using System.ComponentModel.DataAnnotations;
using WebApplication1.Models;

namespace WebApplication1.DTOs;

public class CreateReservationDto
{
    [Required]
    public int RoomId { get; set; }
    [Required]
    public string OrganizerName { get; set; }
    [Required]
    public string Topic { get; set; }
    [Required]
    public DateOnly Date { get; set; }
    
    [Required]
    public TimeOnly  StartTime { get; set; }
    
    [Required]
    public TimeOnly  EndTime { get; set; }
    
    
    public Status?  Status { get; set; }
}