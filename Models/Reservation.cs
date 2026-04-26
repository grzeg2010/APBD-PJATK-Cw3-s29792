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
  public string OrganizerName { get; set; } = string.Empty;
  public string Topic { get; set; } = string.Empty;
  public DateOnly Date { get; set; }
  public TimeOnly StartTime { get; set; }
  public TimeOnly EndTime { get; set; }
  public ReservationStatus Status { get; set; }
}