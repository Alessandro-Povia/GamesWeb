using Microsoft.EntityFrameworkCore;
using GamesWeb.Models;
namespace GamesWeb.Data
{
    public class ApplicationDbContext: DbContext
    {

            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options ):base(options)
            {

            }

        public DbSet <Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
            modelBuilder.Entity<Category>().HasData(

                new Category { Id = 1, DisplayOrder = 1, Name = "RPG" },
                new Category { Id = 2, DisplayOrder = 2, Name = "Horror" },
                new Category { Id = 3, DisplayOrder = 3, Name = "Action" }
            );
            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 1,
                Title = "GTA V",
                Prijs = 29.99,
                Rating = 4,
                Description = "Open world game",
                CategoryId = 3,
                ImageUrl= ""

            },
               new Product
               {
                   Id = 2,
                   Title = "Uncharted",
                   Prijs = 69.99,
                   Rating = 5,
                   Description = "Adventure",
                   CategoryId = 3,
                   ImageUrl = ""
               },
               new Product
               {
                   Id = 3,
                   Title = "Minecraft",
                   Prijs = 34.99,
                   Rating = 4,
                   Description = "Survival",
                   CategoryId = 1,
                   ImageUrl = ""
               });
            
               
        }
    }
}
