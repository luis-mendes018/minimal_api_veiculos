using minimal_api_veiculos.Dominio.Entidades;

namespace minimal_api_veiculos.Infra.Interfaces;

public interface IVeiculoService
{
    List<Veiculo> GetAll(int pagina = 1, string nome= null, string marca = null);

    Veiculo GetById(int id);
    void Create(Veiculo veiculo);
    void Update(Veiculo veiculo);
    void Delete(Veiculo veiculo);
}
