using Microsoft.EntityFrameworkCore; 
using senyth.Models;

namespace senyth.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base (options)
        {
        }
        public DbSet<Cadastro> CadastroDB { get; set; }
    }
}