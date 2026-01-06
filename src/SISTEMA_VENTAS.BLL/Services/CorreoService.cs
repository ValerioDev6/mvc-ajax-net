using System.Net;
using System.Net.Mail;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Interfaces;

namespace SISTEMA_VENTAS.BLL.Services;

public class CorreoService : ICorreoService
{
    private readonly IUnitOfWork _unitOfWork;

    public CorreoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> SendCorreo(string CorreoDestino, string Asunto, string Mensaje)
    {
        try
        {
            var query = await _unitOfWork.Configuracion.ConsultAsync(c =>
                c.Recurso.Equals("Servicio_Correo")
            );

            var config = query.ToDictionary(
                keySelector: c => c.Propiedad,
                elementSelector: c => c.Valor
            );

            var credentials = new NetworkCredential(config["Correo"], config["Clave"]);

            var correo = new MailMessage()
            {
                From = new MailAddress(config["Correo"]!, "Sistema de Ventas"),
                Subject = Asunto,
                Body = Mensaje,
                IsBodyHtml = true,
            };

            correo.To.Add(new MailAddress(CorreoDestino));

            var clientServer = new SmtpClient()
            {
                Host = config["Host"]!,
                Port = int.Parse(config["Puerto"]!),
                Credentials = credentials,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                EnableSsl = true,
            };

            clientServer.Send(correo);

            return true;
        }
        catch
        {
            return false;
        }
    }
}
