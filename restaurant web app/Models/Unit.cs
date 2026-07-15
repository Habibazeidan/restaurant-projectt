namespace restaurant_web_app.Models
{
    public class Unit
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();

    }
}
