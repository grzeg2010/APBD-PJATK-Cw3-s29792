using System.ComponentModel.DataAnnotations;

namespace APBD_PJATK_Cw3_s29792.Models;

public enum ReservationStatus
{
    Planned,
    Confirmed,
    Cancelled
}

public class Reservation
{
  public int Id { get; set; }
  public int RoomId { get; set; }
  [Required]
  public string OrganizerName { get; set; }
  [Required]
  public string Topic { get; set; }
  public DateOnly Date { get; set; }
  public TimeOnly StartTime { get; set; }
  public TimeOnly EndTime { get; set; }
  public ReservationStatus Status { get; set; }
}