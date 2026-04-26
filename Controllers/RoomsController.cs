using APBD_PJATK_Cw3_s29792.Data;
using APBD_PJATK_Cw3_s29792.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD_PJATK_Cw3_s29792.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] int? minCapacity = null,
        [FromQuery] bool? hasProjector = null,
        [FromQuery] bool? activeOnly = null
        )
    {
        var result = Database.Rooms.AsEnumerable();

        if (minCapacity.HasValue) result = result.Where(r => r.Capacity >= minCapacity.Value);
        if (hasProjector.HasValue) result = result.Where(r => r.HasProjector == hasProjector.Value);
        if (activeOnly == true) result = result.Where(r => r.IsActive == true);

        return Ok(result.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById([FromRoute] int id)
    {
        var result = Database.Rooms.FirstOrDefault(r => r.Id == id);
        if (result is not null) return Ok(result);
        return NotFound($"Error 404: Room with id {id} not found.");
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuilding([FromRoute] string buildingCode)
    {
        return Ok(Database.Rooms.Where(r => r.BuildingCode == buildingCode));
    }

    [HttpPost]
    public IActionResult Add([FromBody] Room room)
    {
        room.Id = Database.NextRoomId();
        Database.Rooms.Add(room);

        return CreatedAtAction(
            nameof(GetById),
            new { id = room.Id },
            room
        );
    }

    [HttpPut("{id:int}")]
    public IActionResult Update([FromRoute] int id, [FromBody] Room newRoom)
    {
        var room = Database.Rooms.FirstOrDefault(r => r.Id == id);
        
        if (room is not null)
        {
            room.Name = newRoom.Name;
            room.BuildingCode = newRoom.BuildingCode;
            room.Capacity = newRoom.Capacity;
            room.HasProjector = newRoom.HasProjector;
            room.IsActive = newRoom.IsActive;
            room.Floor = newRoom.Floor;
            return Ok(room);
        }
        return NotFound($"Error 404: Room with id {id} not found.");
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var room = Database.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null) return NotFound($"Error 404: Room with id {id} not found.");

        var hasFutureReservations = Database.Reservations.Any(r => r.RoomId == id &&
                                                                   r.Date >= DateOnly.FromDateTime(DateTime.Today));
        if (hasFutureReservations) return Conflict($"Error 409: Room with id {id} has future reservations.");
        
        Database.Rooms.Remove(room);
        return NoContent();
        
    }
}

