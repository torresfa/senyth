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
        public DbSet<OsImagem> OsImagemDB { get; set; }
        public DbSet<Usuario> UsuarioDB { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OsImagem>()
                .HasOne(imagem => imagem.Os)
                .WithMany(os => os.Imagens)
                .HasForeignKey(imagem => imagem.IdOs)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
