using Microsoft.EntityFrameworkCore;
//using PruebaASPNET.Models


namespace PruebaASPNET.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }

        // Se agregan los Modelos/EntitdadesJPA (EntityFramework)
    }
}
