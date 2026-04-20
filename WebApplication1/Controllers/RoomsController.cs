
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;

using WebApplication1.Models;


namespace WebApplication1.Controllers;


[ApiController]
[Route("api/[controller]")]
public class RoomsController: ControllerBase
{
// return Ok(); // 200
// return Created(); // 201
// return NoContent(); // 204
// return BadRequest(); // 400
// return NotFound(); // 404
// return Problem(); // 500
    public static List<Room> rooms =
    [
        new Room
        {
            Id = 1,
            Name = "John",
            BuildingCode = "1A",
            Floor = 1,
            Capacity = 10,
            HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 2,
            Name = "John",
            BuildingCode = "1A",
            Floor = 1,
            Capacity = 10,
            HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 3,
            Name = "John",
            BuildingCode = "1A",
            Floor = 2,
            Capacity = 10,
            HasProjector = true,
            IsActive = false
        },
        new Room
        {
        Id = 4,
        Name = "John",
        BuildingCode = "1A",
        Floor = 2,
        Capacity = 10,
        HasProjector = true,
        IsActive = true
        },
        new Room
        {
        Id = 5,
        Name = "John",
        BuildingCode = "2A",
        Floor = 1,
        Capacity = 10,
        HasProjector = true,
        IsActive = true
        }
    ]; 


    
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? lastName)
    {
        return Ok(rooms.Select(e => new RoomDto
        {
            Id = e.Id,
            Name = e.Name,
            BuildingCode = e.BuildingCode,
            Floor = e.Floor,
            Capacity = e.Capacity,
            HasProjector = e.HasProjector,
            IsActive = e.IsActive
        }));
    }



}