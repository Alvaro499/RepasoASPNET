namespace PruebaASPNET.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        
        //Foreign Key
        public int CategoryId { get; set; }
        //Propiedad de Navegación
        public Category Category { get; set; } = new Category();
    }
}


/*
 
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaASPNET.Models
{
    [Table("Products")]     // equivalente a @Table(name = "products")
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]   // tipo exacto en SQL
        public decimal Price { get; set; }

        // Clave foránea explícita
        // Equivalente a @Column(name = "category_id")
        public int CategoryId { get; set; }

        // Relación muchos a uno
        // Equivalente a @ManyToOne y @JoinColumn(name = "category_id")
        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }
    }
} 

 */