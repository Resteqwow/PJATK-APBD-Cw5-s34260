using System.Runtime.InteropServices.JavaScript;

namespace WebApplication1.Controllers;

using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;

using WebApplication1.Models;




[ApiController]
[Route("api/[controller]")]
public class ReservationController:ControllerBase
{
    public static List<Reservation> reservations =
    [
        new Reservation
        {
            Id = 1,
            RoomId = 1,
            OrganizerName = "Flondra",
            Topic = "Flondrowanie",
            Date = new DateOnly(2026, 5, 20),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(20, 30),
            Status = Status.PLANNED
        },
        new Reservation
        {
            Id = 2,
            RoomId = 1,
            OrganizerName = "Flondra",
            Topic = "Ponglowanie",
            Date = new DateOnly(2026, 5, 20),
            StartTime = new TimeOnly(20, 45),
            EndTime = new TimeOnly(21, 30),
            Status = Status.PLANNED
        },
        new Reservation
        {
            Id = 3,
            RoomId = 2,
            OrganizerName = "Flimba",
            Topic = "Flimbowanie",
            Date = new DateOnly(2026, 4, 20),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(11, 30),
            Status = Status.CONFIRMED
        },
        new Reservation
        {
            Id = 4,
            RoomId = 2,
            OrganizerName = "Flondra",
            Topic = "Flondrowanie",
            Date = new DateOnly(2026, 4, 21),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(20, 30),
            Status = Status.CANCELLED
        },
        new Reservation
        {
            Id = 5,
            RoomId = 4,
            OrganizerName = "Pongla",
            Topic = "Ponglenie",
            Date = new DateOnly(2026, 4, 20),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(20, 30),
            Status = Status.CONFIRMED
        },
        new Reservation
        {
            Id = 6,
            RoomId = 4,
            OrganizerName = "Pongla",
            Topic = "Ponglenie",
            Date = new DateOnly(2026, 4, 21),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(20, 30),
            Status = Status.PLANNED
        }
    ];
    
    
    
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] Status? status,
        [FromQuery] int? roomId
    )
    {

        var query = reservations;


        if (date.HasValue )
            query = query.Where(e => e.Date == date.Value).ToList();
        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value).ToList();
        if (roomId.HasValue)
            query = query.Where(e => e.RoomId == roomId.Value).ToList();
        
        
        if (!query.Any())
            return NotFound($"all rooms filtered out");
        
        return Ok(query.Select(e => new ReservationDto
        {
            Id = e.Id,
            RoomId = e.RoomId,
            OrganizerName = e.OrganizerName,
            Topic = e.Topic,
            Date = e.Date,
            StartTime = e.StartTime,
            EndTime = e.EndTime,
            Status = e.Status,
        }));
    }



}