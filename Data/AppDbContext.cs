using Microsoft.EntityFrameworkCore; 
using senyth.Models;

namespace senyth.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base (options)
        {
        }
        public DbSet<Cliente> ClienteDB { get; set; }
        public DbSet<Servico> ServicoDB { get; set; }
        public DbSet<Os> OsDB { get; set; }
    }
}