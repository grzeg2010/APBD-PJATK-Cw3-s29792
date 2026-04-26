using APBD_PJATK_Cw3_s29792.Models;

namespace APBD_PJATK_Cw3_s29792.Data;

public static class Database
{
    public static List<Room> Rooms { get; } =
    [
        new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true,  IsActive = true  },
        new Room { Id = 2, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true,  IsActive = true  },
        new Room { Id = 3, Name = "Sala 305", BuildingCode = "A", Floor = 3, Capacity = 15, HasProjector = false, IsActive = true  },
        new Room { Id = 4, Name = "Sala 010", BuildingCode = "C", Floor = 0, Capacity = 50, HasProjector = true,  IsActive = true  },
        new Room { Id = 5, Name = "Archiwum", BuildingCode = "C", Floor = 1, Capacity = 8,  HasProjector = false, IsActive = false },
    ];

    public static List<Reservation> Reservations { get; } =
    [
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Nowak",       Topic = "Wprowadzenie do ASP.NET Core", Date = new DateOnly(2026, 5, 5),  StartTime = new TimeOnly(8,  0), EndTime = new TimeOnly(10, 0), Status = ReservationStatus.Confirmed },
        new Reservation { Id = 2, RoomId = 1, OrganizerName = "Maria Wiśniewska", Topic = "REST API – dobre praktyki",    Date = new DateOnly(2026, 5, 5),  StartTime = new TimeOnly(11, 0), EndTime = new TimeOnly(13, 0), Status = ReservationStatus.Planned    },
        new Reservation { Id = 3, RoomId = 2, OrganizerName = "Anna Kowalska",    Topic = "Warsztaty z HTTP i REST",      Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(12,30), Status = ReservationStatus.Confirmed },
        new Reservation { Id = 4, RoomId = 3, OrganizerName = "Piotr Zając",      Topic = "Code review session",          Date = new DateOnly(2026, 4, 28), StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(15, 0), Status = ReservationStatus.Planned    },
        new Reservation { Id = 5, RoomId = 4, OrganizerName = "Ewa Malinowska",   Topic = "Egzamin końcowy",              Date = new DateOnly(2026, 6, 15), StartTime = new TimeOnly(9,  0), EndTime = new TimeOnly(12, 0), Status = ReservationStatus.Planned    },
        new Reservation { Id = 6, RoomId = 2, OrganizerName = "Tomasz Dąbrowski", Topic = "Konsultacje indywidualne",     Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(14, 0), Status = ReservationStatus.Cancelled  },
    ];

    public static int NextRoomId()        => Rooms.Count        == 0 ? 1 : Rooms.Max(r => r.Id) + 1;
    public static int NextReservationId() => Reservations.Count == 0 ? 1 : Reservations.Max(r => r.Id) + 1;
}
