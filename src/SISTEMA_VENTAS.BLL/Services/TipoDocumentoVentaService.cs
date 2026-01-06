using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Interfaces;

namespace SISTEMA_VENTAS.BLL.Services;

public class TipoDocumentoVentaService : ITipoDocumentoVentaService
{
    private readonly IUnitOfWork _unitOfWork;

    public TipoDocumentoVentaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<DOMAIN.Entities.TipoDocumentoVenta>> ListaAsync()
    {
        var TipoDocumentoVenta = await _unitOfWork.TipoDocumentoVenta.ConsultAsync();

        return TipoDocumentoVenta.ToList();
    }
}
