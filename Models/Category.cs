namespace PruebaASPNET.Models
{
    public class Category
    {

        public int Id { get; set; }
        public String Name { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();

    }
}DEPURAR --> RECORDAR
    SISTEMA DE ERRORES --->

/*
 
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaASPNET.Models
{
    // [Table] es opcional; por defecto se llama "Categories" (plural)
    [Table("Categories")]   // como @Table(name = "categories")
    public class Category
    {
        [Key]               // como @Id
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // como @GeneratedValue(strategy = IDENTITY)
        public int Id { get; set; }

        [Required]          // como @Column(nullable = false)
        [MaxLength(100)]    // como @Column(length = 100)
        public string Name { get; set; } = string.Empty;

        // Relación uno a muchos: una categoría tiene muchos productos
        // Equivalente a @OneToMany(mappedBy = "category")
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
 
 */