using minimal_api_veiculos.Dominio.DTOs;
using minimal_api_veiculos.Dominio.Entidades;
using minimal_api_veiculos.Infra.Db;
using minimal_api_veiculos.Infra.Interfaces;

namespace minimal_api_veiculos.Dominio.Servicos;

public class AdminService : IAdminService
{
    private readonly AppDbContext _context;

    public AdminService(AppDbContext context)
    {
        _context = context;
    }

    public Administrador Login(LoginDTO loginDTO)
    {
        var adm = _context.Administradores.Where(a => a.Email == loginDTO.Email
         && a.Senha == loginDTO.Senha).FirstOrDefault();
            return adm;        
    }
}
