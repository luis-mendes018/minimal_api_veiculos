using System.ComponentModel.DataAnnotations;

namespace minimal_api_veiculos.Dominio.Entidades;

public class Administrador
{
    public int Id { get; set; }

    [Required]
    [StringLength(255)]
    public string Email { get; set; }

    [Required]
    [StringLength(50)]
    public string Senha { get; set; }

    [StringLength(10)]
    public string Perfil { get; set; }
}
