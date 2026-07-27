using System.ComponentModel.DataAnnotations.Schema;

namespace restaurant_web_app.Models;

public class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int? AddressId { get; set; }
    public Address? Address { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Now;
    public string? Notes { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
