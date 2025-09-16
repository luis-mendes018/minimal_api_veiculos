using minimal_api_veiculos.Dominio.DTOs;
using minimal_api_veiculos.Dominio.Entidades;

namespace minimal_api_veiculos.Infra.Interfaces;

public interface IAdminService
{
     Administrador Login(LoginDTO loginDTO);
}
