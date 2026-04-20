using System.ComponentModel.DataAnnotations;
using WebApplication1.Models;

namespace WebApplication1.DTOs;

public class UpdateReservationDto
{
    public int? RoomId { get; set; }
    public string? OrganizerName { get; set; }
    public string? Topic { get; set; }
    public DateOnly? Date { get; set; }
    public TimeOnly? StartTime { get; set; }
    
    public TimeOnly?  EndTime { get; set; }
    
    
    public Status?  Status { get; set; }
}