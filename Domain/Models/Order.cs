using System;

namespace Domain.Models;

public class Order
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public DateOnly OrderDate { get; set; }
    public string Status { get; set; }
    public int TotalAmount { get; set; }
    public DateOnly CreatedAt { get; set; }
    public DateOnly UpdatedAt { get; set; }
}
