using Microsoft.EntityFrameworkCore;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public ProductService(IUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<List<Producto>> ListaAsync()
        {
            var query = await _unitOfWork.Product.ConsultAsync();
            return query.Include(c => c.IdCategoriaNavigation).ToList();
        }

        public async Task<Producto> CreateAsync(
            Producto entity,
            Stream imagen = null!,
            string nombreImagen = ""
        )
        {
            try
            {
                var producto_exists = await _unitOfWork.Product.GetEntityAsync(p =>
                    p.CodigoBarra == entity.CodigoBarra
                );

                if (producto_exists != null)
                {
                    throw new TaskCanceledException("El código de barra ya existe");
                }

                // 🔥 LIMPIAR LA NAVEGACIÓN ANTES DE INSERTAR
                entity.IdCategoriaNavigation = null!;

                if (imagen != null)
                {
                    var (urlFoto, publicId) = await _cloudinaryService.SubirImagenProducto(
                        imagen,
                        nombreImagen
                    );
                    entity.UrlImagen = urlFoto;
                    entity.NombreImagen = publicId;
                }

                var producto_creado = await _unitOfWork.Product.CreateAsync(entity);

                if (producto_creado.IdProducto == 0)
                {
                    throw new TaskCanceledException("No se pudo crear el producto");
                }

                var query = await _unitOfWork.Product.ConsultAsync(p =>
                    p.IdProducto == producto_creado.IdProducto
                );

                producto_creado = query.Include(c => c.IdCategoriaNavigation).First();

                return producto_creado;
            }
            catch
            {
                throw;
            }
        }

        public async Task<Producto> EditarAsync(Producto entity, Stream imagen = null!)
        {
            try
            {
                var producto_encontrado = await _unitOfWork.Product.GetEntityAsync(p =>
                    p.IdProducto == entity.IdProducto
                );

                if (producto_encontrado == null)
                {
                    throw new TaskCanceledException("El producto no existe");
                }

                // Verificar si el código de barra ya existe en otro producto
                var producto_codigo = await _unitOfWork.Product.GetEntityAsync(p =>
                    p.CodigoBarra == entity.CodigoBarra && p.IdProducto != entity.IdProducto
                );

                if (producto_codigo != null)
                {
                    throw new TaskCanceledException(
                        "El código de barra ya existe en otro producto"
                    );
                }

                // Actualizar campos
                producto_encontrado.IdCategoria = entity.IdCategoria;
                producto_encontrado.Stock = entity.Stock;
                producto_encontrado.Precio = entity.Precio;
                producto_encontrado.EsActivo = entity.EsActivo;
                producto_encontrado.CodigoBarra = entity.CodigoBarra;

                // Si se envía una nueva imagen
                if (imagen != null)
                {
                    // Eliminar imagen anterior si existe
                    if (!string.IsNullOrEmpty(producto_encontrado.NombreImagen))
                    {
                        await _cloudinaryService.EliminarImagen(producto_encontrado.NombreImagen);
                    }

                    var (urlFoto, publicId) = await _cloudinaryService.SubirImagenProducto(
                        imagen,
                        entity.NombreImagen!
                    );
                    producto_encontrado.UrlImagen = urlFoto;
                    producto_encontrado.NombreImagen = publicId;
                }

                bool respuesta = await _unitOfWork.Product.UpdateAsync(producto_encontrado);

                if (!respuesta)
                {
                    throw new TaskCanceledException("No se pudo actualizar el producto");
                }

                var query = await _unitOfWork.Product.ConsultAsync(p =>
                    p.IdProducto == producto_encontrado.IdProducto
                );

                producto_encontrado = query.Include(c => c.IdCategoriaNavigation).First();

                return producto_encontrado;
            }
            catch
            {
                throw;
            }
        }

        public async Task<Producto> GetByIdAsync(int IdProducto)
        {
            try
            {
                var query = await _unitOfWork.Product.ConsultAsync(p => p.IdProducto == IdProducto);
                var producto = query.Include(c => c.IdCategoriaNavigation).FirstOrDefault();

                if (producto == null)
                {
                    throw new TaskCanceledException("El producto no existe");
                }

                return producto;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> EliminarAsync(int IdProducto)
        {
            try
            {
                var producto_encontrado = await _unitOfWork.Product.GetEntityAsync(p =>
                    p.IdProducto == IdProducto
                );

                if (producto_encontrado == null)
                {
                    throw new TaskCanceledException("El producto no existe");
                }

                // Eliminar imagen de Cloudinary si existe
                if (!string.IsNullOrEmpty(producto_encontrado.NombreImagen))
                {
                    await _cloudinaryService.EliminarImagen(producto_encontrado.NombreImagen);
                }

                bool respuesta = await _unitOfWork.Product.DeleteAsync(producto_encontrado);

                if (!respuesta)
                {
                    throw new TaskCanceledException("No se pudo eliminar el producto");
                }

                return respuesta;
            }
            catch
            {
                throw;
            }
        }
    }
}
