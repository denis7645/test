using System.ComponentModel.DataAnnotations;

namespace Fitness_Gym.Models;

public class ScheduleSlot
{
    [Key]
    public int Code { get; set; }

    public int TrainerCode { get; set; }
    public Trainer? Trainer { get; set; }

    public DateTime SlotDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int Capacity { get; set; } = 1;
}
