namespace apbd_s34366_cw6;

using Models;

public class DataStorage {
    public List<Room> Rooms { get; set; } = new() {
        new Room { Id = 2, Name = "Lab67", BuildingCode = "A", Floor = 1, Capacity = 15, HasProjector = false, IsActive = true },
        new Room { Id = 3, Name = "Audytorium", BuildingCode = "B", Floor = 0, Capacity = 100, HasProjector = true, IsActive = true },
        new Room { Id = 4, Name = "Aula", BuildingCode = "C", Floor = 2, Capacity = 10, HasProjector = true, IsActive = false }
    };

    public List<Reservation> Reservations { get; set; } = new() { new Reservation { 
            Id = 1, 
            RoomId = 1, 
            OrganizerName = "Ala Makota", 
            Topic = "Podstawy AWS", 
            Date = new DateTime(
            2026, 
            5, 
            10), 
            StartTime = new TimeOnly(
                8, 
                0), 
            EndTime = new TimeOnly(
                10, 
                0),
            Status = ReservationStatus.Confirmed }
    };
}