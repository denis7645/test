using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Fitness_Gym.Models;


public class MembershipType
{
	[Key] public int Code { get; set; }
	public string Name { get; set; } = string.Empty;
	public decimal Price { get; set; }
	public int DurationsDay { get; set; }
	public string Type { get; set; } = string.Empty;
}
