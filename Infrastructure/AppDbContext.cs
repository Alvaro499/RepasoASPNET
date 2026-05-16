using Microsoft.EntityFrameworkCore;
using PruebaASPNET.Models;
//using PruebaASPNET.Models


namespace PruebaASPNET.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }

        //Vincula entidad como tabla en la base de datos
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        // Se agregan los Modelos/EntitdadesJPA (EntityFramework)

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);

            //Opcional: restricciones de columna Category

            modelBuilder.Entity<Category>()
                .Property(c => c.Name)
                .HasMaxLength(100)
                .IsRequired();


            //Restricciones de Product

            modelBuilder.Entity<Category>()
                .Property(c => c.Name)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");



        }
    }
}
