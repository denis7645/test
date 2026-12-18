using System.ComponentModel.DataAnnotations;

namespace Fitness_Gym.Models;

public class Booking
{
    [Key]
    public int Code { get; set; }

    public int SlotCode { get; set; }
    public ScheduleSlot? Slot { get; set; }

    public int ClientCode { get; set; }
    public Client? Client { get; set; }

    public string Status { get; set; } = "Booked"; // Booked, Cancelled, Attended
}