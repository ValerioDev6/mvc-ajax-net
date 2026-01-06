using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Interfaces
{
    public interface IProductService
    {
        Task<List<Producto>> ListaAsync();
        Task<Producto> CreateAsync(
            Producto entity,
            Stream imagen = null!,
            string nombreImagen = ""
        );
        Task<Producto> EditarAsync(Producto entity, Stream imagen = null!);
        Task<Producto> GetByIdAsync(int IdProducto);
        Task<bool> EliminarAsync(int IdProducto);
    }
}
