using System.Globalization;
using Mapster;
using SISTEMA_VENTAS.DOMAIN.Entities;
using SISTEMA_VENTAS.Web.Models.ViewModels;

namespace SISTEMA_VENTAS.Web.Mappings;

public class NegocioMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        var culturaPeru = new CultureInfo("es-PE");
        config
            .NewConfig<Negocio, VMNegocio>()
            .Map(
                dest => dest.PorcentajeImpuesto,
                src => src.PorcentajeImpuesto.ToString(culturaPeru)
            );

        config
            .NewConfig<VMNegocio, Negocio>()
            .Map(
                dest => dest.PorcentajeImpuesto,
                src => Convert.ToDecimal(src.PorcentajeImpuesto, culturaPeru)
            )
            .Ignore(dest => dest.FechaRegistro)
            .Ignore(dest => dest.NombreLogo!);
    }
}
