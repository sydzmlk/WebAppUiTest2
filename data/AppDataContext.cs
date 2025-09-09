using Microsoft.EntityFrameworkCore;
using System.Data;
using WebAppUi2.Models;

namespace WebAppUi2.data
{
    public class AppDataContext : DbContext
    {
        public AppDataContext(DbContextOptions<AppDataContext>options) : base(options) 
        
            { 


            }


        public DbSet<BookTable> bookTables { get; set; }

        public DbSet<HeroSection> heroSections { get; set; }

        public DbSet<Menu> menus { get; set; }  

        public DbSet<PriceProduct> priceProducts { get; set; }

        public DbSet<Why> whyProducts { get; set; }


    }
}

