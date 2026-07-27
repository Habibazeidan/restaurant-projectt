namespace restaurant_web_app.Models;

public class Address
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public string Label { get; set; } = string.Empty;
    public string AddressText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
