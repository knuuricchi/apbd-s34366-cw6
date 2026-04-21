using System.ComponentModel.DataAnnotations;

namespace apbd_s34366_cw6.Models;

public class Reservation
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "RoomId is required")]
    public int RoomId { get; set; }
    
    [Required(ErrorMessage = "OrganizerName is required")]
    public string OrganizerName { get; set; }
    
    [Required(ErrorMessage = "Topic is required")]
    public string Topic { get; set; }
    
    [Required(ErrorMessage = "Date is required")]
    public DateTime Date { get; set; }
    
    [Required(ErrorMessage = "StartTime is required")]
    public TimeOnly StartTime { get; set; }
    
    [Required(ErrorMessage = "EndTime is required")]
    public TimeOnly EndTime { get; set; }
    public ReservationStatus Status { get; set; }
}