using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Services
{
    public class NegocioService : INegocioService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public NegocioService(IUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<Negocio> ObtenerAsync()
        {
            try
            {
                var negocio_encontrado = await _unitOfWork.Negocio.GetEntityAsync(n =>
                    n.IdNegocio == 1
                );
                return negocio_encontrado;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Negocio> SaveChangesAsync(
            Negocio entity,
            Stream Logo = null!,
            string NombreLogo = ""
        )
        {
            try
            {
                var negocio_encontrado = await _unitOfWork.Negocio.GetEntityAsync(n =>
                    n.IdNegocio == 1
                );

                if (negocio_encontrado == null)
                {
                    throw new TaskCanceledException("No se encontró el negocio");
                }

                // Actualizar campos
                negocio_encontrado.NumeroDocumento = entity.NumeroDocumento;
                negocio_encontrado.Nombre = entity.Nombre;
                negocio_encontrado.Correo = entity.Correo;
                negocio_encontrado.Direccion = entity.Direccion;
                negocio_encontrado.Telefono = entity.Telefono;
                negocio_encontrado.PorcentajeImpuesto = entity.PorcentajeImpuesto;
                negocio_encontrado.SimboloMoneda = entity.SimboloMoneda;

                if (Logo != null)
                {
                    if (!string.IsNullOrEmpty(negocio_encontrado.NombreLogo))
                    {
                        await _cloudinaryService.EliminarImagen(negocio_encontrado.NombreLogo);
                    }

                    var (urlLogo, publicId) = await _cloudinaryService.SubirImagenLogo(
                        Logo,
                        NombreLogo
                    );

                    negocio_encontrado.UrlLogo = urlLogo;
                    negocio_encontrado.NombreLogo = publicId;
                }

                await _unitOfWork.Negocio.UpdateAsync(negocio_encontrado);

                return negocio_encontrado;
            }
            catch
            {
                throw;
            }
        }
    }
}
