using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // <-- Важно!

namespace Fitness_Gym.Models;

public class Client
{
    [Key]
    public int Code { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Phone { get; set; } = string.Empty;

    public int? TrainerCode { get; set; }

    [ForeignKey("TrainerCode")] //Связываем ключ с навигацией
    public Trainer? Trainer { get; set; }
}