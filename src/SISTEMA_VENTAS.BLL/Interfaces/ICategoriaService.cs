using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Interfaces;

public interface ICategoriaService
{
    Task<List<Categoria>> ListaAsync();

    Task<Categoria> CrearAsync(Categoria entity);
    Task<Categoria> EditarAsync(Categoria entity);
    Task<bool> EliminarAsync(int IdCategoria);
}
