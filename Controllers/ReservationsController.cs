using APBD_PJATK_Cw3_s29792.Data;
using APBD_PJATK_Cw3_s29792.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD_PJATK_Cw3_s29792.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] DateOnly? date = null,
        [FromQuery] ReservationStatus? status = null,
        [FromQuery] int? roomId = null
    )
    {
        var result = Database.Reservations.AsEnumerable();

        if (date is not null) result = result.Where(r => r.Date == date.Value);
        if (status is not null) result = result.Where(r => r.Status.Equals(status));
        if (roomId.HasValue) result = result.Where(r => r.RoomId == roomId.Value);

        return Ok(result.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById([FromRoute] int id)
    {
        var result = Database.Reservations.FirstOrDefault(r => r.Id == id);

        if (result is not null) return Ok(result);
        else return NotFound($"Error 404: Reservation with id {id} not found.");
    }

    private IActionResult? ValidateReservation(
        Reservation reservation,
        int? updatedId = null)
    {
        if (reservation.EndTime <= reservation.StartTime)             
            return BadRequest("Error 400: End time must be later than start time.");
        
        var room = Database.Rooms.FirstOrDefault(room => room.Id == reservation.RoomId);
        if (room is null) return NotFound($"Error 404: Room with id {reservation.RoomId} not found.");
        if (!room.IsActive) return BadRequest($"Error 400: Room with id {reservation.RoomId} is inactive.");
        
        var conflict = Database.Reservations.Any(r =>
            r.Id != (updatedId ?? -1) &&
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.StartTime < reservation.EndTime &&
            r.EndTime > reservation.StartTime);
        if (conflict) return Conflict($"Error 409: Room with id {reservation.RoomId} is already reserved during that time.");
        
        return null;
    }

    [HttpPost]
    public IActionResult Add([FromBody] Reservation newReservation)
    {
        var error = ValidateReservation(newReservation);
        if (error is not null) return error;

        newReservation.Id = Database.NextReservationId();
        Database.Reservations.Add(newReservation);

        return CreatedAtAction(
            nameof(GetById),
            new { id = newReservation.Id },
            newReservation
        );
    }

    [HttpPut("{id:int}")]
    public IActionResult Update([FromRoute] int id, [FromBody] Reservation newReservation)
    {
        var reservation = Database.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null) return NotFound($"Error 404: Reservation with id {id} not found.");

        var error = ValidateReservation(newReservation, updatedId: id);
        if (error is not null) return error;
        
        reservation.RoomId = newReservation.RoomId;
        reservation.Date = newReservation.Date;
        reservation.StartTime = newReservation.StartTime;
        reservation.EndTime = newReservation.EndTime;
        reservation.Status = newReservation.Status;
        reservation.OrganizerName = newReservation.OrganizerName;
        reservation.Topic = newReservation.Topic;
        return Ok(reservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var reservation = Database.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation is not null)
        {
            Database.Reservations.Remove(reservation);
            return NoContent();
        }

        return NotFound($"Error 404: Reservation with id {id} not found.");
    }
}