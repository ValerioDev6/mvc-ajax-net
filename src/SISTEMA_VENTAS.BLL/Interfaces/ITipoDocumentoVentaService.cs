using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Interfaces;

public interface ITipoDocumentoVentaService
{
    Task<List<TipoDocumentoVenta>> ListaAsync();
}
