using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Services;

public class RolService : IRolService
{
    private readonly IUnitOfWork _unitOfWork;

    public RolService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Rol>> ListAsync()
    {
        var query = await _unitOfWork.Rol.ConsultAsync();

        return query.ToList();
    }
}
