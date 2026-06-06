using System;

namespace Domain.Models;

public class Subscription
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string PlanType { get; set; }
    public int MealPerDay { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal Price { get; set; }
    public DateOnly CreatedAt { get; set; }
    public DateOnly UpdatedAt { get; set; }
    public bool IsActive { get; set; }
}
