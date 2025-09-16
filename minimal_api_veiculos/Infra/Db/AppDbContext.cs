using Microsoft.EntityFrameworkCore;

using minimal_api_veiculos.Dominio.Entidades;

namespace minimal_api_veiculos.Infra.Db;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Administrador> Administradores { get; set; }
    public DbSet<Veiculo> Veiculos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>().HasData(
            new Administrador
            {
                Id = 1,
                Email = "admin.teste@gmail.com",
                Senha = "123",
                Perfil = "Admin"
            }
        );
    }

}
