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
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    
    {

        var reservation = reservations.FirstOrDefault(e => e.Id == id);


        if (reservation is null)
            return NotFound($"reservation with id {id} not found");
        
        
        return Ok(new ReservationDto
        {
            Id = reservation.Id,
            RoomId = reservation.RoomId,
            OrganizerName = reservation.OrganizerName,
            Topic = reservation.Topic,
            Date = reservation.Date,
            StartTime = reservation.StartTime,
            EndTime = reservation.EndTime,
            Status = reservation.Status,
        });
    }
    
    
    [HttpPost]
    public IActionResult Add( CreateReservationDto dto)
    {
        if (dto.StartTime >= dto.EndTime)
            return BadRequest($"End time {dto.EndTime} has to be greater than start time {dto.StartTime}");

        bool roomValidation = true;
        foreach (var room in RoomsController.rooms)
        {
            if (room.Id == dto.RoomId)
            {
                if (!room.IsActive)
                    return BadRequest($"Room with id {room.Id} is not active");
                roomValidation = false;
            }
        }
        if(roomValidation)
            return BadRequest($"Room with id {dto.RoomId} doesnt exist");
        
        
        
        
        
        var reservationValidation = reservations.Where(e=>e.Date==dto.Date 
                                                          && e.RoomId == dto.RoomId
                                                          && e.StartTime <= dto.EndTime
                                                          && e.EndTime >= dto.StartTime
                                                          && e.Status != Status.CANCELLED).ToList();
        
        
        
        if (reservationValidation.Any())
            return BadRequest(
                $"time collides with reservation Id {reservationValidation[0].Id} ");
        
        
        var reservation = new Reservation()
        {

            Id = reservations.Max(e => e.Id) + 1,
            RoomId = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic = dto.Topic,
            Date = dto.Date,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Status = dto.Status ?? Status.PLANNED,
        };
        reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    
    
    
    
    
    
    
    

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateReservationDto dto)
    {
        var reservation = reservations.FirstOrDefault(e => e.Id == id);
        if (reservation is null)
            return NotFound($"Reservation with id {id} not found");
        
        if (dto.StartTime >= dto.EndTime)
            return BadRequest($"End time {dto.EndTime} has to be greater than start time {dto.StartTime}");
        
        var reservationValidation = reservations.Where(e=>e.Date==(dto.Date ?? reservation.Date)
                                                          && e.RoomId == (dto.RoomId ?? reservation.RoomId)
                                                          && e.StartTime <= (dto.EndTime ?? reservation.EndTime)
                                                          && e.EndTime >= (dto.StartTime ??  reservation.StartTime)
                                                          && e.Status != Status.CANCELLED).ToList();
        
        
        
        if (reservationValidation.Any())
            return BadRequest(
                $"time collides with reservation Id {reservationValidation[0].Id} ");


        
        reservation.RoomId = dto.RoomId ??  reservation.RoomId;
        reservation.OrganizerName = dto.OrganizerName ?? reservation.OrganizerName;
        reservation.Topic = dto.Topic ??  reservation.Topic;
        reservation.Date = dto.Date ??  reservation.Date;
        reservation.StartTime = dto.StartTime ??  reservation.StartTime;
        reservation.EndTime = dto.EndTime ??  reservation.EndTime;
        reservation.Status = dto.Status ?? reservation.Status;
        return NoContent();
    }
    
    



}