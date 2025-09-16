using minimal_api_veiculos.Dominio.Entidades;
using minimal_api_veiculos.Infra.Db;
using minimal_api_veiculos.Infra.Interfaces;

namespace minimal_api_veiculos.Dominio.Servicos;

public class VeiculoService : IVeiculoService
{
    private readonly AppDbContext _context;

    public VeiculoService(AppDbContext context)
    {
        _context = context;
    }
    public List<Veiculo> GetAll(int pagina = 1, string nome = null, string marca = null)
    {
        var query = _context.Veiculos.AsQueryable();

        if (!string.IsNullOrEmpty(nome))
        {
            query = query.Where(v => v.Nome != null && v.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(marca))
        {
            query = query.Where(v => v.Marca != null && v.Marca.Contains(marca, StringComparison.OrdinalIgnoreCase));
        }

        int pageSize = 10;
        return query.Skip((pagina - 1) * pageSize).Take(pageSize).ToList();
    }

    public Veiculo GetById(int id)
    {
        return _context.Veiculos.Where(v => v.Id == id).FirstOrDefault();
    }

    public void Create(Veiculo veiculo)
    {
        _context.Veiculos.Add(veiculo);
        _context.SaveChanges();
    }

    public void Delete(Veiculo veiculo)
    {
        _context.Veiculos.Remove(veiculo);
        _context.SaveChanges();
    }



    public void Update(Veiculo veiculo)
    {
       _context.Veiculos.Update(veiculo);
         _context.SaveChanges();
    }
}
