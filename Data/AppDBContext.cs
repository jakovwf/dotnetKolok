using Microsoft.EntityFrameworkCore;
using webProg;
using webProg.Models;


namespace webProg.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions <AppDBContext> options):base(options){}

        public DbSet<Knjiga> knjiga {get;set;}
        public DbSet<Biblioteka> biblioteka {get;set;}
        public DbSet<Izdavanje> izdavanje {get;set;}
    }
}


