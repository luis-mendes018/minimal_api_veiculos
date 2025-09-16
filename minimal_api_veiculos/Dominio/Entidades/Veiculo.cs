using System.ComponentModel.DataAnnotations;

namespace minimal_api_veiculos.Dominio.Entidades;

public class Veiculo
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Nome { get; set; }

    [StringLength(50)]
    public string Marca { get; set; }

    [StringLength(4)]
    public int Ano { get; set; }
    public string Cor { get; set; }
}
