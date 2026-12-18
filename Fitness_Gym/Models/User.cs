using System.ComponentModel.DataAnnotations;

namespace Fitness_Gym.Models;

public class User
{
    [Key]
    public int Code { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // Admin, Trainer
}