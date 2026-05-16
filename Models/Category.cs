namespace PruebaASPNET.Models
{
    public class Category
    {

        public int Id { get; set; }
        public String Name { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();

    }
}
