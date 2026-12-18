using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Fitness_Gym.Models;

public class Trainer
{
    [Key]
    public int Code { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int ExpYears { get; set; }
    public string Spec{ get; set; } = string.Empty;

    [JsonIgnore]
    public List<Client> Clients { get; set; } = new();
}