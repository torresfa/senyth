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
        public DbSet<OsServico> OsServicoDB { get; set; }
        public DbSet<Usuario> UsuarioDB { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");

            // Estas restrições fazem parte do cadastro, inclusive para requisições concorrentes.
            modelBuilder.Entity<Usuario>(usuario =>
            {
                usuario.Property(u => u.NomeUsuario).IsRequired().HasMaxLength(40);
                usuario.Property(u => u.Email).IsRequired();
                usuario.Property(u => u.SenhaHash).IsRequired();
                usuario.HasIndex(u => u.Email).IsUnique();
                usuario.HasIndex(u => u.NomeUsuario).IsUnique();
            });

            modelBuilder.Entity<OsImagem>()
                .HasOne(imagem => imagem.Os)
                .WithMany(os => os.Imagens)
                .HasForeignKey(imagem => imagem.IdOs)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OsServico>(osServico =>
            {
                osServico.HasKey(item => new { item.IdOs, item.IdServico });
                osServico.HasOne(item => item.Os)
                    .WithMany(os => os.Servicos)
                    .HasForeignKey(item => item.IdOs)
                    .OnDelete(DeleteBehavior.Cascade);
                osServico.HasOne(item => item.Servico)
                    .WithMany()
                    .HasForeignKey(item => item.IdServico)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
