using System.Net.Http.Headers;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Services;

public class CategoriaService : ICategoriaService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Categoria>> ListaAsync()
    {
        var query = await _unitOfWork.Categoria.ConsultAsync();
        return query.ToList();
    }

    public async Task<Categoria> CrearAsync(Categoria entity)
    {
        try
        {
            var categoria_creada = await _unitOfWork.Categoria.CreateAsync(entity);
            if (categoria_creada.IdCategoria == 0)
            {
                throw new TaskCanceledException("No se pudo crear categoria");
            }

            return categoria_creada;
        }
        catch
        {
            throw;
        }
    }

    public async Task<Categoria> EditarAsync(Categoria entity)
    {
        try
        {
            var categoria_encontrada = await _unitOfWork.Categoria.GetEntityAsync(c =>
                c.IdCategoria == entity.IdCategoria
            );
            categoria_encontrada.Descripcion = entity.Descripcion;
            categoria_encontrada.EsActivo = entity.EsActivo;

            bool response = await _unitOfWork.Categoria.UpdateAsync(categoria_encontrada);

            if (!response)
            {
                throw new TaskCanceledException("No se pudo modicar la categoria");
            }

            return categoria_encontrada;
        }
        catch
        {
            throw;
        }
    }

    public async Task<bool> EliminarAsync(int IdCategoria)
    {
        try
        {
            var categoria_encontrada = await _unitOfWork.Categoria.GetEntityAsync(c =>
                c.IdCategoria == IdCategoria
            );
            if (categoria_encontrada == null)
            {
                throw new TaskCanceledException("la categoria no existe");
            }

            bool response = await _unitOfWork.Categoria.DeleteAsync(categoria_encontrada);

            return response;
        }
        catch
        {
            throw;
        }
    }
}
