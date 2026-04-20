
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
    public IActionResult GetAll(
        [FromQuery] int? capacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? isActive
    )
    {

        var query = rooms;


        if (capacity.HasValue )
            query = query.Where(e => e.Capacity >= capacity.Value).ToList();
        if (hasProjector.HasValue)
            query = query.Where(e => e.HasProjector == hasProjector.Value).ToList();
        if (isActive.HasValue)
            query = query.Where(e => e.IsActive == isActive.Value).ToList();
        
        
        if (!query.Any())
            return NotFound($"all rooms filtered out");
        
        return Ok(query.Select(e => new RoomDto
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

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var room = rooms.FirstOrDefault(e => e.Id == id);
        
        if (room is null)
        {
            return NotFound($"room with id {id} not found");
        }
        
        
        return Ok(new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            BuildingCode = room.BuildingCode,
            Floor = room.Floor,
            Capacity = room.Capacity,
            HasProjector = room.HasProjector,
            IsActive = room.IsActive
        });
    }
    [HttpGet("/building/{buildingCode:}")]
    public IActionResult GetByBuildingCode(string buildingCode)
    {
        var filteredRooms = rooms.Where(e => e.BuildingCode == buildingCode).ToList();
        if (!filteredRooms.Any())
            return NotFound($"no rooms with buildingCode {buildingCode}");
        
        return Ok(filteredRooms.Select(e => new RoomDto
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

    [HttpPost]
    public IActionResult Add( CreateRoomDto dto)
    {
        var room = new Room()
        {
            Id = rooms.Max(e => e.Id) + 1,
            Name = dto.Name,
            BuildingCode = dto.BuildingCode,
            Floor = dto.Floor,
            Capacity = dto.Capacity, 
            HasProjector = dto.HasProjector ?? false,
            IsActive = dto.IsActive
        };
        
        rooms.Add(room);
        
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);

    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateRoomDto dto)
    {
        var room = rooms.FirstOrDefault(e => e.Id == id);

        if (room is null)
        {
            return NotFound($"Student with id {id} not found");
        }
        
        room.Name = dto.Name ?? room.Name;
        room.BuildingCode = dto.BuildingCode ?? room.BuildingCode;
        room.Floor = dto.Floor ?? room.Floor;
        room.Capacity= dto.Capacity ?? room.Capacity;
        room.HasProjector = dto.HasProjector ?? room.HasProjector;
        room.IsActive = dto.IsActive ?? room.IsActive;

        return NoContent();

    }
    



}