using System.ComponentModel.DataAnnotations;

namespace Fitness_Gym.Models;


public class Membership
{
	[Key] public int Code { get; set; }
    public int ClientCode { get; set; }
    public Client? Client { get; set; }

    public int TypeCode { get; set; }
    public MembershipType? Type { get; set; }

    public DateTime SaleDate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Amount { get; set; }
    public bool IsFrozen { get; set; } = false; // Флаг заморозки
    public int FrozenDays { get; set; } = 0;    // Сколько всего дней было заморожено
    public DateTime? FreezeStartDate { get; set; }
}

